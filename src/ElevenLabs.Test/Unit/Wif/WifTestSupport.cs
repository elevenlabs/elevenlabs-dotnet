using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using ElevenLabs.Wif;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace ElevenLabs.Tests.Unit.Wif;

/// <summary>One request a <see cref="LoopbackServer"/> received.</summary>
public sealed class Recorded
{
    public string Method = "";
    public string Path = "";
    public string Query = "";
    public Dictionary<string, string> Headers = new(StringComparer.OrdinalIgnoreCase);
    public string Body = "";

    public string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;
}

/// <summary>A reply a <see cref="LoopbackServer"/> sends.</summary>
public sealed class Reply
{
    public int Status = 200;
    public string Body = "";
    public Dictionary<string, string> Headers = new(StringComparer.OrdinalIgnoreCase);
    public TimeSpan Delay;

    /// <summary>Sends the body chunked, then keeps the response open this long before ending it.</summary>
    public TimeSpan StallAfterBody;

    /// <summary>Accepts a WebSocket upgrade, sends this text message and closes.</summary>
    public string? WebSocketMessage;

    public static Reply Json(int status, string body)
    {
        var reply = new Reply { Status = status, Body = body };
        reply.Headers["Content-Type"] = "application/json";
        return reply;
    }

    public static Reply Token(string accessToken, int expiresIn) =>
        Json(
            200,
            "{\"access_token\":\""
                + accessToken
                + "\",\"expires_in\":"
                + expiresIn
                + ",\"issued_token_type\":\"urn:ietf:params:oauth:token-type:access_token\","
                + "\"token_type\":\"Bearer\",\"scope\":\"\"}"
        );

    public static Reply InvalidWifToken() =>
        Json(401, "{\"detail\":{\"status\":\"invalid_wif_token\",\"message\":\"expired\"}}");

    public Reply With(string header, string value)
    {
        Headers[header] = value;
        return this;
    }
}

/// <summary>An HTTP and WebSocket server on 127.0.0.1 that records requests and answers with <see cref="Handler"/>.</summary>
public sealed class LoopbackServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _stop = new();

    public readonly ConcurrentQueue<Recorded> Requests = new();
    public Func<Recorded, Reply> Handler = _ => Reply.Json(200, "{\"ok\":true}");

    public LoopbackServer()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        Port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        Url = "http://127.0.0.1:" + Port.ToString(CultureInfo.InvariantCulture) + "/";
        _listener.Prefixes.Add(Url);
        _listener.Start();
        _ = Task.Run(AcceptLoop);
    }

    public int Port { get; }
    public string Url { get; }
    public int Count => Requests.Count;

    public List<Recorded> All => Requests.ToList();

    private async Task AcceptLoop()
    {
        while (!_stop.IsCancellationRequested)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                return;
            }
            _ = Task.Run(() => Serve(context));
        }
    }

    private async Task Serve(HttpListenerContext context)
    {
        var request = context.Request;
        var recorded = new Recorded
        {
            Method = request.HttpMethod,
            Path = request.Url!.AbsolutePath,
            Query = request.Url.Query,
        };
        foreach (var key in request.Headers.AllKeys)
        {
            if (key != null)
            {
                recorded.Headers[key] = request.Headers[key]!;
            }
        }
        using (var reader = new StreamReader(request.InputStream, Encoding.UTF8))
        {
            recorded.Body = await reader.ReadToEndAsync().ConfigureAwait(false);
        }
        Requests.Enqueue(recorded);
        Reply reply;
        try
        {
            reply = Handler(recorded);
        }
        catch (Exception e)
        {
            reply = new Reply { Status = 500, Body = e.Message };
        }
        if (reply.Delay > TimeSpan.Zero)
        {
            await Task.Delay(reply.Delay).ConfigureAwait(false);
        }
        try
        {
            if (reply.WebSocketMessage != null && request.IsWebSocketRequest)
            {
                var accepted = await context.AcceptWebSocketAsync(null).ConfigureAwait(false);
                using var socket = accepted.WebSocket;
                await socket
                    .SendAsync(
                        new ArraySegment<byte>(Encoding.UTF8.GetBytes(reply.WebSocketMessage)),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None
                    )
                    .ConfigureAwait(false);
                await socket
                    .CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "done", CancellationToken.None)
                    .ConfigureAwait(false);
                return;
            }
            var response = context.Response;
            response.StatusCode = reply.Status;
            foreach (var header in reply.Headers)
            {
                if (header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                {
                    response.ContentType = header.Value;
                }
                else if (header.Key.Equals("Location", StringComparison.OrdinalIgnoreCase))
                {
                    response.RedirectLocation = header.Value;
                }
                else
                {
                    response.Headers[header.Key] = header.Value;
                }
            }
            var bytes = Encoding.UTF8.GetBytes(reply.Body);
            if (reply.StallAfterBody > TimeSpan.Zero)
            {
                response.SendChunked = true;
                await response.OutputStream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
                await response.OutputStream.FlushAsync().ConfigureAwait(false);
                await Task.Delay(reply.StallAfterBody, _stop.Token).ConfigureAwait(false);
                response.Close();
                return;
            }
            response.ContentLength64 = bytes.Length;
            await response.OutputStream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
            response.Close();
        }
        catch (Exception)
        {
            // the client went away
        }
    }

    public void Dispose()
    {
        _stop.Cancel();
        try
        {
            _listener.Stop();
            _listener.Close();
        }
        catch (Exception)
        {
            // already stopped
        }
    }
}

/// <summary>Collects log lines as "level message".</summary>
public sealed class RecordingLoggerFactory : ILoggerFactory
{
    public readonly ConcurrentQueue<string> Lines = new();

    public List<string> All => Lines.ToList();

    public ILogger CreateLogger(string categoryName) => new Recorder(this);

    public void AddProvider(ILoggerProvider provider) { }

    public void Dispose() { }

    private sealed class Recorder(RecordingLoggerFactory owner) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter
        )
        {
            var level = logLevel switch
            {
                LogLevel.Debug or LogLevel.Trace => "debug",
                LogLevel.Information => "info",
                LogLevel.Warning => "warn",
                _ => "error",
            };
            owner.Lines.Enqueue(level + " " + formatter(state, exception));
        }
    }
}

/// <summary>Shared fixtures: an injected environment, a test clock, a recording logger and canned answers.</summary>
public abstract class WifTestSupport
{
    public const string Pool = "urn:elevenlabs-xi:workload_identity_federation:p";
    public const string Resource = "urn:elevenlabs-xi:api_key:k";
    public const string SourceToken = "eyJhbGciOiJSUzI1NiJ9.eyJzdWIiOiJ3b3JrbG9hZCJ9.c2lnbmF0dXJl";

    protected readonly ConcurrentDictionary<string, string> EnvVars = new();
    protected RecordingLoggerFactory Logs = new();
    protected string Dir = "";
    private string? _clock;
    private string? _realApiKey;

    [SetUp]
    public void InjectEnvironment()
    {
        // The generated client constructor reads ELEVENLABS_API_KEY from the process itself.
        _realApiKey = global::System.Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY");
        global::System.Environment.SetEnvironmentVariable("ELEVENLABS_API_KEY", null);
        EnvVars.Clear();
        Logs = new RecordingLoggerFactory();
        Dir = Path.Combine(Path.GetTempPath(), "wif-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Dir);
        _clock = null;
        Env.Lookup = name => EnvVars.TryGetValue(name, out var value) ? value : null;
        WifClock.Reset();
    }

    [TearDown]
    public void RestoreEnvironment()
    {
        global::System.Environment.SetEnvironmentVariable("ELEVENLABS_API_KEY", _realApiKey);
        Logs.Dispose();
        Env.Lookup = global::System.Environment.GetEnvironmentVariable;
        WifClock.NanoTime = () =>
            (long)(global::System.Diagnostics.Stopwatch.GetTimestamp() * (1e9 / global::System.Diagnostics.Stopwatch.Frequency));
        WifClock.WallMillis = () => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        WifClock.Reset();
        try
        {
            Directory.Delete(Dir, true);
        }
        catch (Exception)
        {
            // best effort
        }
    }

    /// <summary>Sets the test clock to <paramref name="value"/> seconds.</summary>
    protected void Clock(double value)
    {
        if (_clock == null)
        {
            _clock = Path.Combine(Dir, "clock");
            EnvVars[WifClock.TestClockEnv] = _clock;
        }
        var tmp = Path.Combine(Dir, "clock.tmp");
        File.WriteAllText(tmp, value.ToString(CultureInfo.InvariantCulture));
        File.Copy(tmp, _clock, true);
    }

    protected ILogger Logger() => WorkloadIdentityAuth.LoggerFrom(Logs);

    protected static WorkloadIdentityCredentials Credentials(TokenSource source) =>
        new(Pool, Resource, source);

    protected static WorkloadIdentityCredentials StaticCredentials() =>
        Credentials(TokenSource.Callback(_ => Task.FromResult(SourceToken)));

    protected static Dictionary<string, string> Form(string body)
    {
        var fields = new Dictionary<string, string>();
        foreach (var pair in body.Split('&'))
        {
            var kv = pair.Split(new[] { '=' }, 2);
            fields[Uri.UnescapeDataString(kv[0].Replace('+', ' '))] =
                kv.Length > 1 ? Uri.UnescapeDataString(kv[1].Replace('+', ' ')) : "";
        }
        return fields;
    }

    /// <summary>Runs <paramref name="action"/>, expecting a WIF error of <paramref name="category"/> somewhere in it.</summary>
    protected static async Task<WorkloadIdentityException> ExpectWif(
        WorkloadIdentityErrorCategory category,
        Func<Task> action
    )
    {
        try
        {
            await action();
        }
        catch (Exception e)
        {
            var wif = WorkloadIdentityException.Find(e);
            if (wif == null)
            {
                Assert.Fail("expected a WIF " + WorkloadIdentityException.NameOf(category) + " error, got " + e);
            }
            Assert.That(wif!.Category, Is.EqualTo(category), wif.Message);
            return wif;
        }
        Assert.Fail("expected a WIF " + WorkloadIdentityException.NameOf(category) + " error");
        return null!;
    }

    protected static WorkloadIdentityException ExpectWif(WorkloadIdentityErrorCategory category, Action action) =>
        ExpectWif(
                category,
                () =>
                {
                    action();
                    return Task.CompletedTask;
                }
            )
            .GetAwaiter()
            .GetResult();
}
