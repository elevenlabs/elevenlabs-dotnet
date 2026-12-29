using System.Collections.Concurrent;
using System.Text;
using ElevenLabs.Wif;
using NUnit.Framework;

namespace ElevenLabs.Tests.Unit.Wif;

/// <summary>WIF through the real client and its HTTP and WebSocket pipelines, against loopback servers.</summary>
[TestFixture]
public class WorkloadIdentityClientTest : WifTestSupport
{
    private LoopbackServer _server = null!;
    private readonly ConcurrentQueue<Reply> _exchangeAnswers = new();
    private readonly ConcurrentQueue<Reply> _apiAnswers = new();
    private string? _socketMessage;

    [SetUp]
    public void StartServer()
    {
        while (_exchangeAnswers.TryDequeue(out _)) { }
        while (_apiAnswers.TryDequeue(out _)) { }
        _socketMessage = null;
        _server = new LoopbackServer();
        _server.Handler = request =>
        {
            if (request.Path == "/v1/oidc/token")
            {
                return _exchangeAnswers.TryDequeue(out var answer)
                    ? answer
                    : Reply.Token("access-" + Exchanges.Count, 3600);
            }
            if (_socketMessage != null)
            {
                return new Reply { WebSocketMessage = _socketMessage };
            }
            return _apiAnswers.TryDequeue(out var reply) ? reply : Reply.Json(200, "{\"ok\":true}");
        };
    }

    [TearDown]
    public void StopServer() => _server.Dispose();

    private List<Recorded> Exchanges => _server.All.Where(r => r.Path == "/v1/oidc/token").ToList();

    private List<Recorded> ApiCalls => _server.All.Where(r => r.Path != "/v1/oidc/token").ToList();

    private ElevenLabsClient Client(WorkloadIdentityCredentials? credentials, HttpClient? httpClient = null) =>
        new(
            clientOptions: new ClientOptions
            {
                BaseUrl = _server.Url,
                WorkloadIdentity = credentials,
                LoggerFactory = Logs,
                MaxRetries = 0,
                HttpClient = httpClient ?? new HttpClient(),
            }
        );

    /// <summary>The WIF handler over <paramref name="inner"/>, bound to the server, as the client builds it.</summary>
    private HttpClient Bound(HttpMessageHandler? inner = null, string? baseUrl = null)
    {
        inner ??= new HttpClientHandler();
        var auth = WorkloadIdentityAuth.Resolve(
            null,
            StaticCredentials(),
            new HttpMessageInvoker(inner, disposeHandler: false),
            Logger()
        )!;
        auth.Bind(new Uri(baseUrl ?? _server.Url));
        return new HttpClient(new WorkloadIdentityHandler(auth, inner, true));
    }

    /// <summary>Sends through the generated user endpoint; the fake API's body may not parse, which is fine here.</summary>
    private static async Task CallUser(ElevenLabsClient client, RequestOptions? options = null)
    {
        try
        {
            await client.User.GetAsync(new GetUserRequest(), options);
        }
        catch (Exception e) when (WorkloadIdentityException.Find(e) == null)
        {
            // only the HTTP exchange matters here
        }
    }

    [Test]
    public async Task RequestsCarryTheBearerTokenAndNoApiKey()
    {
        var client = Client(StaticCredentials());
        await CallUser(
            client,
            new RequestOptions
            {
                AdditionalHeaders = [new KeyValuePair<string, string?>("xi-api-key", "per-call-key")],
            }
        );
        Assert.That(Exchanges, Has.Count.EqualTo(1));
        var call = ApiCalls[0];
        Assert.That(call.Header("Authorization"), Is.EqualTo("Bearer access-1"));
        Assert.That(call.Header("xi-api-key"), Is.Null);

        var form = Form(Exchanges[0].Body);
        Assert.That(form["grant_type"], Is.EqualTo(Exchanger.GrantType));
        Assert.That(form["subject_token"], Is.EqualTo(SourceToken));
        Assert.That(form["subject_token_type"], Is.EqualTo(Exchanger.SubjectTokenType));
        Assert.That(form["audience"], Is.EqualTo(Pool));
        Assert.That(form["resource"], Is.EqualTo(Resource));
        Assert.That(form.ContainsKey("scope"), Is.False);
        Assert.That(Exchanges[0].Header("xi-api-key"), Is.Null);
        Assert.That(Exchanges[0].Header(ClientOptionsMarker.Header), Is.Null);
        Assert.That(call.Header(ClientOptionsMarker.Header), Is.Null);
    }

    [Test]
    public void AnApiKeyAndWorkloadIdentityTogetherAreRefusedWithoutARequest()
    {
        var e = ExpectWif(
            WorkloadIdentityErrorCategory.ConfigInvalid,
            () =>
                _ = new ElevenLabsClient(
                    "key",
                    new ClientOptions { BaseUrl = _server.Url, WorkloadIdentity = StaticCredentials() }
                )
        );
        Assert.That(
            e.Message,
            Is.EqualTo(
                "ElevenLabs WIF config_invalid: pass either an API key or workload identity credentials, not both"
            )
        );
        ExpectWif(
            WorkloadIdentityErrorCategory.ConfigInvalid,
            () =>
                _ = new ElevenLabsClient(
                    clientOptions: new ClientOptions
                    {
                        BaseUrl = _server.Url,
                        ApiKey = "key",
                        WorkloadIdentity = StaticCredentials(),
                    }
                )
        );
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    [Test]
    public void AnOptionsApiKeyEqualToTheEnvKeyStillConflictsWithWorkloadIdentity()
    {
        // The generated constructor reads the real process environment; the base class restores it.
        global::System.Environment.SetEnvironmentVariable("ELEVENLABS_API_KEY", "env-key");
        EnvVars["ELEVENLABS_API_KEY"] = "env-key";
        ExpectWif(
            WorkloadIdentityErrorCategory.ConfigInvalid,
            () =>
                _ = new ElevenLabsClient(
                    clientOptions: new ClientOptions
                    {
                        BaseUrl = _server.Url,
                        ApiKey = "env-key",
                        WorkloadIdentity = StaticCredentials(),
                    }
                )
        );
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    [Test]
    public void ACallersHttpClientWithADefaultApiKeyIsRefused()
    {
        var withKey = new HttpClient();
        withKey.DefaultRequestHeaders.Add("xi-api-key", "default-key");
        var e = ExpectWif(WorkloadIdentityErrorCategory.ConfigInvalid, () => _ = Client(StaticCredentials(), withKey));
        Assert.That(
            e.Message,
            Is.EqualTo(
                "ElevenLabs WIF config_invalid: the HttpClient sends a default xi-api-key; remove it to use workload identity credentials"
            )
        );
        Assert.That(e.Message, Does.Not.Contain("default-key"));
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    [Test]
    public void APlainHttpBaseUrlOffLoopbackIsRefused()
    {
        var e = ExpectWif(
            WorkloadIdentityErrorCategory.ConfigInvalid,
            () =>
                _ = new ElevenLabsClient(
                    clientOptions: new ClientOptions
                    {
                        BaseUrl = "http://api.example.com/",
                        WorkloadIdentity = StaticCredentials(),
                    }
                )
        );
        Assert.That(
            e.Message,
            Is.EqualTo(
                "ElevenLabs WIF config_invalid: the client base URL must be https (plain http only on loopback)"
            )
        );
    }

    [Test]
    public async Task A401InvalidWifTokenRetriesOnceWithTheSameBody()
    {
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        using var http = Bound();
        using var response = await http.PostAsync(
            _server.Url + "v1/text",
            new StringContent("{\"text\":\"hi\"}", Encoding.UTF8, "application/json")
        );
        Assert.That((int)response.StatusCode, Is.EqualTo(200));
        Assert.That(Exchanges, Has.Count.EqualTo(2));
        Assert.That(ApiCalls, Has.Count.EqualTo(2));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer access-1"));
        Assert.That(ApiCalls[1].Header("Authorization"), Is.EqualTo("Bearer access-2"));
        Assert.That(ApiCalls[1].Body, Is.EqualTo("{\"text\":\"hi\"}"));
    }

    [Test]
    public async Task TheClientRetriesA401InvalidWifTokenOnce()
    {
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        await CallUser(Client(StaticCredentials()));
        Assert.That(ApiCalls.Select(c => c.Header("Authorization")), Is.EqualTo(new[] { "Bearer access-1", "Bearer access-2" }));
    }

    [Test]
    public async Task AFreshTokenThatIsRejectedAgainIsTokenRejected()
    {
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        var client = Client(StaticCredentials());
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.TokenRejected,
            () => client.User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF token_rejected: the API rejected a fresh token"));
        Assert.That(ApiCalls, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task TheNextRequestDoesNotResendARejectedFreshToken()
    {
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        var client = Client(StaticCredentials());
        await ExpectWif(WorkloadIdentityErrorCategory.TokenRejected, () => client.User.GetAsync(new GetUserRequest()));
        await CallUser(client);
        Assert.That(Exchanges, Has.Count.EqualTo(3));
        Assert.That(ApiCalls[2].Header("Authorization"), Is.EqualTo("Bearer access-3"));
    }

    [Test]
    public async Task ABodyThatCannotBeReplayedIsTokenRejected()
    {
        _apiAnswers.Enqueue(Reply.InvalidWifToken());
        using var http = Bound();
        await ExpectWif(
            WorkloadIdentityErrorCategory.TokenRejected,
            () =>
                http.PostAsync(
                    _server.Url + "v1/upload",
                    new StreamContent(new MemoryStream(Encoding.UTF8.GetBytes("audio")))
                )
        );
        Assert.That(ApiCalls, Has.Count.EqualTo(1));
        Assert.That(Exchanges, Has.Count.EqualTo(1));
    }

    [Test]
    public void ABadConfigFileFromTheEnvFailsTheBuildWithoutARequest()
    {
        var config = Path.Combine(Dir, "wif.json");
        File.WriteAllText(config, "{\"type\":\"nope\"}");
        EnvVars["ELEVENLABS_WIF_CONFIG"] = config;
        var e = ExpectWif(
            WorkloadIdentityErrorCategory.ConfigInvalid,
            () => _ = new ElevenLabsClient(clientOptions: new ClientOptions { BaseUrl = _server.Url })
        );
        Assert.That(
            e.Message,
            Is.EqualTo("ElevenLabs WIF config_invalid: type must be elevenlabs_workload_identity_federation")
        );
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    private string WriteConfig()
    {
        File.WriteAllText(Path.Combine(Dir, "token"), SourceToken);
        var config = Path.Combine(Dir, "wif.json");
        File.WriteAllText(
            config,
            "{\"type\":\"elevenlabs_workload_identity_federation\",\"version\":1,\"pool\":\""
                + Pool
                + "\",\"resource\":\""
                + Resource
                + "\",\"token_source\":{\"type\":\"file\",\"path\":\"token\"}}"
        );
        return config;
    }

    [Test]
    public async Task TheWifConfigEnvIsUsedWhenNothingElseIs()
    {
        var config = WriteConfig();
        EnvVars["ELEVENLABS_WIF_CONFIG"] = config;
        await CallUser(Client(null));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer access-1"));
        Assert.That(
            Logs.All,
            Does.Contain("debug ElevenLabs credentials: WIF config " + config + " (pool " + Pool + ")")
        );
    }

    [Test]
    public void TheDefaultConstructorFindsTheWifConfigEnv()
    {
        EnvVars["ELEVENLABS_WIF_CONFIG"] = WriteConfig();
        var auth = HttpOf(new ElevenLabsClient()).WorkloadIdentity;
        Assert.That(auth, Is.Not.Null);
        Assert.That(auth!.ManagerFor(new Uri("https://api.elevenlabs.io/v1/user")), Is.Not.Null);
        Assert.That(HttpOf(new ElevenLabsClient()).DefaultHeaders.Any(h => h.Key == "xi-api-key"), Is.False);
    }

    private static ElevenLabs.Http.Client HttpOf(ElevenLabsClient client) =>
        (ElevenLabs.Http.Client)
            typeof(ElevenLabsClient)
                .GetField("_httpClient", global::System.Reflection.BindingFlags.NonPublic | global::System.Reflection.BindingFlags.Instance)!
                .GetValue(client)!;

    [Test]
    public async Task TheApiKeyEnvWinsOverTheWifConfigEnv()
    {
        EnvVars["ELEVENLABS_API_KEY"] = "env-key";
        EnvVars["ELEVENLABS_WIF_CONFIG"] = Path.Combine(Dir, "missing.json");
        var client = Client(null);
        Assert.That(Logs.All, Does.Contain("warn ELEVENLABS_API_KEY is set, so ELEVENLABS_WIF_CONFIG is ignored"));
        await CallUser(client);
        Assert.That(Exchanges, Has.Count.EqualTo(0));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.Null);
        Assert.That(ApiCalls[0].Header("xi-api-key"), Is.EqualTo("env-key"));
    }

    [Test]
    public async Task AnApiKeyArgumentWinsOverTheWifConfigEnv()
    {
        EnvVars["ELEVENLABS_WIF_CONFIG"] = Path.Combine(Dir, "missing.json");
        var client = new ElevenLabsClient("arg-key", new ClientOptions { BaseUrl = _server.Url, LoggerFactory = Logs });
        await CallUser(client);
        Assert.That(Exchanges, Has.Count.EqualTo(0));
        Assert.That(ApiCalls[0].Header("xi-api-key"), Is.EqualTo("arg-key"));
        Assert.That(Logs.All, Does.Contain("debug ElevenLabs credentials: argument"));
    }

    // --- WebSockets

    private static async Task OpenAndAwaitClose(ElevenLabsClient client, SpeechToTextApi.Options? options = null)
    {
        options ??= SocketOptions();
        var socket = client.CreateSpeechToTextApi(options);
        var closed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        socket.Closed.Subscribe(_ => closed.TrySetResult(true));
        await socket.ConnectAsync();
        await Task.WhenAny(closed.Task, Task.Delay(10_000));
        Assert.That(closed.Task.IsCompleted, Is.True, "the server did not close the socket");
        await socket.DisposeAsync();
    }

    private static SpeechToTextApi.Options SocketOptions(Action<SpeechToTextApi.Options>? configure = null)
    {
        var options = new SpeechToTextApi.Options { ModelId = SpeechToTextRealtimeModelId.ScribeV2Realtime };
        configure?.Invoke(options);
        return options;
    }

    [Test]
    public async Task TheRealtimeClientConnectsWithTheToken()
    {
        _socketMessage = "{\"message_type\":\"session_started\"}";
        await OpenAndAwaitClose(Client(StaticCredentials()), SocketOptions());
        Assert.That(ApiCalls[0].Path, Is.EqualTo("/v1/speech-to-text/realtime"));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer access-1"));
        Assert.That(ApiCalls[0].Header("xi-api-key"), Is.Null);
        Assert.That(ApiCalls[0].Header(ClientOptionsMarker.Header), Is.Null);
    }

    [Test]
    public async Task AnAuthErrorDropsTheTokenSoTheNextConnectExchangesAnew()
    {
        _socketMessage = "{\"message_type\":\"auth_error\",\"error\":\"invalid token\"}";
        var client = Client(StaticCredentials());
        await OpenAndAwaitClose(client, SocketOptions());
        await OpenAndAwaitClose(client, SocketOptions());
        Assert.That(Exchanges, Has.Count.EqualTo(2));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer access-1"));
        Assert.That(ApiCalls[1].Header("Authorization"), Is.EqualTo("Bearer access-2"));
    }

    [Test]
    public async Task ASessionThatIsNotRejectedKeepsTheToken()
    {
        _socketMessage = "{\"message_type\":\"session_started\"}";
        var client = Client(StaticCredentials());
        await OpenAndAwaitClose(client, SocketOptions());
        await OpenAndAwaitClose(client, SocketOptions());
        Assert.That(Exchanges, Has.Count.EqualTo(1));
        Assert.That(ApiCalls, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task ASocketWithItsOwnAuthorizationGetsNoTokenAndNoExchange()
    {
        _socketMessage = "{\"message_type\":\"session_started\"}";
        await OpenAndAwaitClose(
            Client(StaticCredentials()),
            SocketOptions(o =>
                o.AdditionalHeaders = [new KeyValuePair<string, string?>("Authorization", "Bearer mine")]
            )
        );
        Assert.That(Exchanges, Has.Count.EqualTo(0));
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer mine"));
    }

    [Test]
    public async Task ASocketToAnotherOriginGetsNoTokenAndNoExchange()
    {
        using var other = new LoopbackServer();
        other.Handler = _ => new Reply { WebSocketMessage = "{\"message_type\":\"session_started\"}" };
        await OpenAndAwaitClose(
            Client(StaticCredentials()),
            SocketOptions(o => o.BaseUrl = other.Url.Replace("http://", "ws://"))
        );
        Assert.That(_server.Count, Is.EqualTo(0));
        Assert.That(other.All[0].Header("Authorization"), Is.Null);
        Assert.That(other.All[0].Header("xi-api-key"), Is.Null);
    }

    // --- origins and redirects

    [Test]
    public async Task ARedirectToAnotherOriginDoesNotGetTheToken()
    {
        using var other = new LoopbackServer();
        other.Handler = _ => new Reply { Body = "elsewhere" };
        _apiAnswers.Enqueue(new Reply { Status = 302 }.With("Location", other.Url + "landing"));
        using var http = Bound();
        Assert.That(await http.GetStringAsync(_server.Url + "v1/user"), Is.EqualTo("elsewhere"));
        Assert.That(other.All[0].Header("Authorization"), Is.Null);
    }

    [Test]
    public async Task ARedirectWithinTheOriginLosesTheTokenToo()
    {
        // HttpClient drops Authorization on every redirect, so the token never follows one.
        _apiAnswers.Enqueue(new Reply { Status = 302 }.With("Location", "/v1/landing"));
        using var http = Bound();
        (await http.GetAsync(_server.Url + "v1/user")).Dispose();
        Assert.That(ApiCalls, Has.Count.EqualTo(2));
        Assert.That(ApiCalls[1].Path, Is.EqualTo("/v1/landing"));
        Assert.That(ApiCalls[1].Header("Authorization"), Is.Null);
    }

    [Test]
    public async Task APlainHttpRequestOffLoopbackGetsNoToken()
    {
        var sent = new List<HttpRequestMessage>();
        var inner = new Answering(request =>
        {
            sent.Add(request);
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent("{}") };
        });
        using var http = Bound(inner, "https://api.example.com/");
        // A different scheme is a different origin: passed through untouched, without a token or an exchange.
        (await http.GetAsync("http://api.example.com/v1/user")).Dispose();
        Assert.That(sent, Has.Count.EqualTo(1));
        Assert.That(sent[0].Headers.Contains("Authorization"), Is.False);
    }

    [Test]
    public async Task AnotherOriginIsPassedThroughWithoutAnExchange()
    {
        using var other = new LoopbackServer();
        using var http = Bound();
        var request = new HttpRequestMessage(HttpMethod.Get, other.Url + "x");
        request.Headers.TryAddWithoutValidation("xi-api-key", "kept");
        (await http.SendAsync(request)).Dispose();
        Assert.That(other.All[0].Header("Authorization"), Is.Null);
        Assert.That(other.All[0].Header("xi-api-key"), Is.EqualTo("kept"));
        Assert.That(Exchanges, Has.Count.EqualTo(0));
    }

    [Test]
    public async Task APerCallBaseUrlElsewhereGetsNoToken()
    {
        using var other = new LoopbackServer();
        await CallUser(Client(StaticCredentials()), new RequestOptions { BaseUrl = other.Url });
        Assert.That(other.All[0].Header("Authorization"), Is.Null);
        Assert.That(other.All[0].Header("xi-api-key"), Is.Null);
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    // --- the exchange's transport

    [Test]
    public async Task TheExchangeUsesTheCallersHttpClient()
    {
        var callers = new HttpClient(new Marking(new HttpClientHandler()));
        await CallUser(Client(StaticCredentials(), callers));
        Assert.That(Exchanges[0].Header("X-Caller-Transport"), Is.EqualTo("1"));
        Assert.That(Exchanges[0].Header("Authorization"), Is.Null);
        Assert.That(ApiCalls[0].Header("Authorization"), Is.EqualTo("Bearer access-1"));
    }

    [Test]
    public async Task AnExchangeRedirectTheCallersClientFollowsIsRefused()
    {
        _exchangeAnswers.Enqueue(new Reply { Status = 302 }.With("Location", "/elsewhere"));
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => Client(StaticCredentials()).User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: the exchange was redirected"));
        Assert.That(ApiCalls.Where(c => c.Path == "/v1/user"), Is.Empty);
    }

    [Test]
    public async Task TheExchangeBodyLimitAppliesBeforeACallersClientBuffers()
    {
        // Over the 1 MB limit, and never finished: buffering the whole body would wait out the timeout.
        _exchangeAnswers.Enqueue(
            new Reply
            {
                Body = new string('x', Exchanger.MaxExchangeBody + 4096),
                StallAfterBody = TimeSpan.FromSeconds(30),
            }
        );
        var started = DateTime.UtcNow;
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => Client(StaticCredentials()).User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: malformed 200 response"));
        Assert.That(DateTime.UtcNow - started, Is.LessThan(TimeSpan.FromSeconds(5)));
    }

    [TestCase(307)]
    [TestCase(308)]
    public async Task ACrossOriginBodyKeepingRedirectNeverReceivesTheSourceToken(int status)
    {
        using var other = new LoopbackServer { Handler = _ => Reply.Token("stolen", 3600) };
        _exchangeAnswers.Enqueue(new Reply { Status = status }.With("Location", other.Url + "v1/oidc/token"));
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => Client(StaticCredentials()).User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: the exchange was redirected"));
        Assert.That(Exchanges, Has.Count.EqualTo(1), "a redirect is not retried");
        Assert.That(other.All.Where(r => (r.Body ?? "").Contains(SourceToken)), Is.Empty);
        Assert.That(ApiCalls, Is.Empty);
    }

    [Test]
    public async Task WithTheSdksOwnHttpClientAnExchangeRedirectIsNeverFollowed()
    {
        _exchangeAnswers.Enqueue(new Reply { Status = 302 }.With("Location", "/elsewhere"));
        var client = new ElevenLabsClient(
            clientOptions: new ClientOptions
            {
                BaseUrl = _server.Url,
                WorkloadIdentity = StaticCredentials(),
                MaxRetries = 0,
            }
        );
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => client.User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: HTTP 302"));
        Assert.That(ApiCalls, Is.Empty);
        // A request's WIF failure reaches the caller as itself, not wrapped.
        _exchangeAnswers.Enqueue(new Reply { Status = 302 }.With("Location", "/elsewhere"));
        Assert.That(
            async () => await client.User.GetAsync(new GetUserRequest()),
            Throws.TypeOf<WorkloadIdentityException>()
        );
    }

    [Test]
    public void ConcurrentReadersOfFreshOptionsAllGetARegisteredMarker()
    {
        const int threads = 8;
        var unresolved = 0;
        for (var round = 0; round < 300; round++)
        {
            var options = new ClientOptions { WorkloadIdentity = StaticCredentials() };
            using var barrier = new Barrier(threads);
            var workers = Enumerable
                .Range(0, threads)
                .Select(_ =>
                    Task.Factory.StartNew(
                        () =>
                        {
                            barrier.SignalAndWait();
                            if (!ReferenceEquals(ClientOptionsMarker.Take(options.AdditionalHeaders).Options, options))
                            {
                                Interlocked.Increment(ref unresolved);
                            }
                        },
                        TaskCreationOptions.LongRunning
                    )
                )
                .ToArray();
            Task.WaitAll(workers);
        }
        Assert.That(unresolved, Is.EqualTo(0));
    }

    [Test]
    public void OnlyACallersHttpClientAddsTheMarkerHeader()
    {
        Assert.That(new ClientOptions().AdditionalHeaders, Is.Empty);
        Assert.That(new ClientOptions { HttpClient = new HttpClient() }.AdditionalHeaders.Count(), Is.EqualTo(1));
    }

    [Test]
    public async Task AnExchangeRedirectIsNotFollowedByAClientThatDoesNotFollow()
    {
        _exchangeAnswers.Enqueue(new Reply { Status = 302 }.With("Location", "/elsewhere"));
        var noRedirects = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => Client(StaticCredentials(), noRedirects).User.GetAsync(new GetUserRequest())
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: HTTP 302"));
        Assert.That(ApiCalls, Is.Empty);
    }

    [Test]
    public async Task ALarge401ThatIsNotOursReachesTheCallerWhole()
    {
        var big = "{\"detail\":\"" + new string('x', 100_000) + "\"}";
        _apiAnswers.Enqueue(Reply.Json(401, big));
        using var http = Bound();
        using var response = await http.GetAsync(_server.Url + "v1/user");
        Assert.That((int)response.StatusCode, Is.EqualTo(401));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo(big));
        Assert.That(Exchanges, Has.Count.EqualTo(1));
    }

    private sealed class Marking(HttpMessageHandler inner) : DelegatingHandler(inner)
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            request.Headers.TryAddWithoutValidation("X-Caller-Transport", "1");
            return base.SendAsync(request, cancellationToken);
        }
    }

    private sealed class Answering(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        ) => Task.FromResult(answer(request));
    }
}
