using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ElevenLabs.Wif;
using NUnit.Framework;

namespace ElevenLabs.Tests.Unit.Wif;

/// <summary>
/// Runs the shared WIF conformance scenarios against the real client. Needs the conformance repo
/// (WIF_CONFORMANCE_DIR, else ~/elevenlabs/wif-conformance) and Go, or WIF_CONFORMANCE_URL for a running fake
/// server; skipped otherwise.
/// </summary>
[TestFixture]
[NonParallelizable]
public class ConformanceTest : WifTestSupport
{
    private const double ClockStart = 1000;
    private static readonly HttpClient Control = new();
    private static Process? _server;
    private static string? _serverUrl;
    private static string? _skipReason;
    private readonly ConcurrentQueue<string> _messages = new();

    private static string ConformanceDir()
    {
        var configured = global::System.Environment.GetEnvironmentVariable("WIF_CONFORMANCE_DIR");
        if (!string.IsNullOrEmpty(configured))
        {
            return configured;
        }
        var home = global::System.Environment.GetFolderPath(global::System.Environment.SpecialFolder.UserProfile);
        return Path.Combine(home, "elevenlabs", "wif-conformance");
    }

    public static IEnumerable<TestCaseData> Scenarios()
    {
        var dir = Path.Combine(ConformanceDir(), "scenarios");
        if (!Directory.Exists(dir))
        {
            yield return new TestCaseData("").SetName("conformance scenarios (repo not found)");
            yield break;
        }
        foreach (var path in Directory.GetFiles(dir, "*.json").OrderBy(p => p, StringComparer.Ordinal))
        {
            yield return new TestCaseData(path).SetName(Path.GetFileNameWithoutExtension(path));
        }
    }

    [OneTimeTearDown]
    public void StopServer()
    {
        try
        {
            _server?.Kill();
        }
        catch (InvalidOperationException)
        {
            // already gone
        }
        _server = null;
        _serverUrl = null;
    }

    private static string ServerUrl()
    {
        if (_serverUrl != null)
        {
            return _serverUrl;
        }
        if (_skipReason != null)
        {
            Assert.Ignore(_skipReason);
        }
        var url = global::System.Environment.GetEnvironmentVariable("WIF_CONFORMANCE_URL");
        if (!string.IsNullOrEmpty(url))
        {
            return _serverUrl = url;
        }
        var dir = ConformanceDir();
        if (!File.Exists(Path.Combine(dir, "go.mod")))
        {
            _skipReason = "conformance repo not found at " + dir;
            Assert.Ignore(_skipReason);
        }
        var binary = Path.Combine(Path.GetTempPath(), "wif-fake-server-" + Guid.NewGuid().ToString("N"));
        Process build;
        try
        {
            build = Process.Start(
                new ProcessStartInfo("go", $"build -o \"{binary}\" ./cmd/wif-fake-server")
                {
                    WorkingDirectory = dir,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                }
            )!;
        }
        catch (global::System.ComponentModel.Win32Exception)
        {
            _skipReason = "go is not installed";
            Assert.Ignore(_skipReason);
            throw;
        }
        var output = build.StandardOutput.ReadToEnd() + build.StandardError.ReadToEnd();
        build.WaitForExit();
        Assert.That(build.ExitCode, Is.EqualTo(0), "building the fake server:\n" + output);
        _server = Process.Start(new ProcessStartInfo(binary) { RedirectStandardOutput = true })!;
        var line = _server.StandardOutput.ReadLine();
        var listening = line == null ? null : JsonNode.Parse(line)?["listening"]?.GetValue<string>();
        Assert.That(listening, Is.Not.Null, "fake server printed " + line);
        return _serverUrl = listening!;
    }

    [TestCaseSource(nameof(Scenarios))]
    public async Task Scenario(string path)
    {
        if (path == "")
        {
            Assert.Ignore("conformance repo not found at " + ConformanceDir());
        }
        var serverUrl = ServerUrl();
        var scenario = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var driver = scenario["driver"]?.AsObject() ?? new JsonObject();
        var setup = await Reset(serverUrl, scenario);

        foreach (var env in new[] { setup["env"], driver["env"] })
        {
            if (env is JsonObject vars)
            {
                foreach (var v in vars)
                {
                    EnvVars[v.Key] = v.Value!.GetValue<string>();
                }
            }
        }
        var now = ClockStart;
        Clock(now);

        var configPath = Path.Combine(Dir, "wif.json");
        File.WriteAllText(configPath, Config(scenario, Dir, setup["source_token"]?.GetValue<string>() ?? "").ToJsonString());
        var envConfig = driver["env_config"]?.GetValue<bool>() ?? false;
        if (envConfig)
        {
            EnvVars["ELEVENLABS_WIF_CONFIG"] = configPath;
        }

        var baseUrl = setup["base_url"]!.GetValue<string>();
        var options = new ClientOptions { BaseUrl = baseUrl, LoggerFactory = Logs, MaxRetries = 0 };
        ElevenLabsClient client;
        if (driver["client"]?.GetValue<string>() == "api_key_arg")
        {
            client = new ElevenLabsClient(driver["api_key"]!.GetValue<string>(), options);
        }
        else if (!envConfig)
        {
            client = new ElevenLabsClient(
                clientOptions: new ClientOptions
                {
                    BaseUrl = baseUrl,
                    LoggerFactory = Logs,
                    MaxRetries = 0,
                    WorkloadIdentity = WorkloadIdentityCredentials.FromFile(configPath),
                }
            );
        }
        else
        {
            // The client must find ELEVENLABS_WIF_CONFIG itself, so the environment precedence is what runs.
            client = new ElevenLabsClient(clientOptions: options);
        }

        foreach (var step in driver["steps"]?.AsArray() ?? new JsonArray())
        {
            var expectNode = step!["expect"];
            var expected =
                expectNode == null ? "ok"
                : expectNode.GetValueKind() == JsonValueKind.String ? expectNode.GetValue<string>()
                : expectNode.ToJsonString();
            if (step["advance_clock"] != null)
            {
                now += step["advance_clock"]!.GetValue<double>();
                Clock(now);
            }
            else if (step["websocket"] != null)
            {
                Assert.That(step["websocket"]!.GetValue<string>(), Is.EqualTo("/v1/speech-to-text/realtime"));
                Assert.That(await OpenWebSocket(client), Is.EqualTo(expected), "websocket");
            }
            else
            {
                Assert.That(step["call"]!.GetValue<string>(), Is.EqualTo("GET /v1/user"));
                var n = Math.Max(step["parallel"]?.GetValue<int>() ?? 1, 1);
                var outcomes = await Task.WhenAll(Enumerable.Range(0, n).Select(_ => Task.Run(() => CallUser(client))));
                foreach (var got in outcomes)
                {
                    Assert.That(got, Is.EqualTo(expected), "outcomes " + string.Join(", ", outcomes));
                }
            }
        }
        await CheckReport(serverUrl);
    }

    private static async Task<JsonNode> Reset(string serverUrl, JsonObject scenario)
    {
        var serverHalf = scenario.DeepClone().AsObject();
        serverHalf.Remove("driver");
        using var response = await Control.PostAsync(
            serverUrl + "/_control/reset",
            new StringContent(serverHalf.ToJsonString(), Encoding.UTF8, "application/json")
        );
        var body = await response.Content.ReadAsStringAsync();
        Assert.That((int)response.StatusCode, Is.EqualTo(200), "reset: " + body);
        return JsonNode.Parse(body)!;
    }

    private static JsonObject Config(JsonObject scenario, string runDir, string sourceToken)
    {
        var tokenSource = new JsonObject();
        var kind = scenario["source"]?["type"]?.GetValue<string>();
        if (kind == "static")
        {
            File.WriteAllText(Path.Combine(runDir, "source-token"), sourceToken);
            tokenSource["type"] = "file";
            tokenSource["path"] = "source-token";
        }
        else
        {
            tokenSource["type"] = kind == "github" ? "github_actions" : kind;
            var audience = scenario["source"]?["audience"]?.GetValue<string>();
            if (!string.IsNullOrEmpty(audience))
            {
                tokenSource["audience"] = audience;
            }
        }
        var config = new JsonObject
        {
            ["type"] = "elevenlabs_workload_identity_federation",
            ["version"] = 1,
            ["pool"] = scenario["pool"]!.GetValue<string>(),
            ["resource"] = scenario["resource"]!.GetValue<string>(),
            ["token_source"] = tokenSource,
        };
        var scope = scenario["scope"]?.GetValue<string>();
        if (!string.IsNullOrEmpty(scope))
        {
            config["scope"] = scope;
        }
        return config;
    }

    /// <summary>The generated endpoint; failing to parse the fake API's body still means HTTP succeeded.</summary>
    private async Task<string> CallUser(ElevenLabsClient client)
    {
        try
        {
            await client.User.GetAsync(new GetUserRequest());
            return "ok";
        }
        catch (Exception e)
        {
            return Classify(e);
        }
    }

    private string Classify(Exception e)
    {
        var wif = WorkloadIdentityException.Find(e);
        if (wif != null)
        {
            _messages.Enqueue(wif.Message);
            _messages.Enqueue(e.ToString());
            return wif.CategoryName;
        }
        for (var t = e; t != null; t = t.InnerException)
        {
            if (t is ElevenLabsClientApiException { StatusCode: >= 200 and < 300 })
            {
                return "ok"; // The fake API's body is not a User; the HTTP call itself succeeded.
            }
            if (t is ElevenLabsClientApiException api)
            {
                _messages.Enqueue(api.ToString());
                return api.StatusCode.ToString(CultureInfo.InvariantCulture);
            }
            if (t is JsonException)
            {
                return "ok";
            }
        }
        _messages.Enqueue(e.ToString());
        return "error: " + e;
    }

    /// <summary>Opens a socket through the SDK's own connect path and closes it right after the handshake.</summary>
    private async Task<string> OpenWebSocket(ElevenLabsClient client)
    {
        var socket = client.CreateSpeechToTextApi(
            new SpeechToTextApi.Options { ModelId = SpeechToTextRealtimeModelId.ScribeV2Realtime }
        );
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await socket.ConnectAsync(timeout.Token);
            return "ok";
        }
        catch (Exception e)
        {
            return Classify(e);
        }
        finally
        {
            await socket.DisposeAsync();
        }
    }

    private async Task CheckReport(string serverUrl)
    {
        var report = JsonNode.Parse(await Control.GetStringAsync(serverUrl + "/_control/report"))!;
        if (report["passed"]?.GetValue<bool>() != true)
        {
            Assert.Fail(
                "conformance failures:\n"
                    + string.Join("\n", (report["failures"]?.AsArray() ?? new JsonArray()).Select(f => f!.ToString()))
            );
        }
        var visible = string.Join("\n", Logs.All) + "\n" + string.Join("\n", _messages);
        var leaked = (report["secrets"]?.AsArray() ?? new JsonArray())
            .Select(s => s!.GetValue<string>())
            .Count(s => s.Length > 0 && visible.Contains(s, StringComparison.Ordinal));
        // A count only: the failure message must not repeat the leaked values.
        Assert.That(leaked, Is.EqualTo(0), leaked + " credential(s) leaked into logs or errors");
    }
}
