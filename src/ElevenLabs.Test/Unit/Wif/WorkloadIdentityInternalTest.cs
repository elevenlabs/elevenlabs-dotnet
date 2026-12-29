using System.Collections.Concurrent;
using ElevenLabs.Wif;
using NUnit.Framework;

namespace ElevenLabs.Tests.Unit.Wif;

/// <summary>The exchange, the sources, the clock and the token cache, against a loopback server.</summary>
[TestFixture]
public class WorkloadIdentityInternalTest : WifTestSupport
{
    private const string SourceJws =
        "eyJhbGciOiJSUzI1NiJ9.eyJpc3MiOiJpc3N1ZXIiLCJzdWIiOiJ3b3JrbG9hZCJ9.c2lnbmF0dXJl";

    private LoopbackServer _server = null!;
    private int _exchanges;
    private Func<int, Reply> _exchangeBody = null!;
    private Func<Recorded, Reply>? _sources;
    private readonly ConcurrentQueue<long> _sleeps = new();

    [SetUp]
    public void StartServer()
    {
        _exchanges = 0;
        _exchangeBody = ExchangeBody;
        _sources = null;
        while (_sleeps.TryDequeue(out _)) { }
        _server = new LoopbackServer();
        _server.Handler = request =>
            request.Path == "/v1/oidc/token" ? _exchangeBody(Interlocked.Increment(ref _exchanges))
            : _sources != null ? _sources(request)
            : new Reply { Status = 404 };
    }

    [TearDown]
    public void StopServer() => _server.Dispose();

    private static Reply ExchangeBody(int n) =>
        Reply.Json(
            200,
            "{\"access_token\":\"at-" + n + "\",\"expires_in\":3600,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}"
        );

    private Exchanger NewExchanger(TokenSource source)
    {
        var x = new Exchanger(
            new Uri(_server.Url),
            Credentials(source),
            new HttpMessageInvoker(new HttpClientHandler())
        );
        x.Sleep = ms =>
        {
            _sleeps.Enqueue(ms);
            return Task.CompletedTask;
        };
        return x;
    }

    private Exchanger ShortTimeoutExchanger(TokenSource source)
    {
        var x = NewExchanger(source);
        x.CallbackTimeout = TimeSpan.FromMilliseconds(50);
        return x;
    }

    private TokenManager Manager(TokenSource source) => new(NewExchanger(source), Logger());

    private static TokenSource Fixed(string token) => TokenSource.Callback(_ => Task.FromResult(token));

    private static async Task<string> Fetch(TokenSource source) =>
        SourceHttp.CheckJws(source.Describe(), await source.FetchAsync(CancellationToken.None));

    private string HostPort => "127.0.0.1:" + _server.Port;

    // --- a source that never answers

    [Test]
    public async Task AHungSourceFailsTheAttemptAtItsDeadline()
    {
        var release = new TaskCompletionSource<bool>();
        var started = DateTime.UtcNow;
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () =>
                ShortTimeoutExchanger(
                        TokenSource.Callback(async _ =>
                        {
                            await release.Task;
                            return SourceJws;
                        })
                    )
                    .FetchSourceTokenAsync()
        );
        release.SetResult(true);
        Assert.That(e.Message, Does.Contain("callback source did not answer within 0.05 s"));
        Assert.That(DateTime.UtcNow - started, Is.LessThan(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public async Task TheExchangeRetriesPastAHungSource()
    {
        var calls = 0;
        await ShortTimeoutExchanger(
                TokenSource.Callback(async _ =>
                {
                    if (Interlocked.Increment(ref calls) == 1)
                    {
                        await Task.Delay(10_000);
                    }
                    return SourceJws;
                })
            )
            .ExchangeAsync();
        Assert.That(calls, Is.EqualTo(2));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    [Test]
    public async Task ASourceThatAlwaysHangsDoesNotWedgeLaterExchanges()
    {
        var hang = true;
        var manager = new TokenManager(
            ShortTimeoutExchanger(
                TokenSource.Callback(_ =>
                {
                    // Ignores the cancellation entirely.
                    while (Volatile.Read(ref hang))
                    {
                        Thread.Sleep(10);
                    }
                    return Task.FromResult(SourceJws);
                })
            ),
            Logger()
        );
        await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => manager.GetAsync(default));
        Volatile.Write(ref hang, false);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
    }

    [Test]
    public async Task ACallbackMayStillUseItsTokenAfterTheDeadline()
    {
        var used = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () =>
                ShortTimeoutExchanger(
                        TokenSource.Callback(async token =>
                        {
                            try
                            {
                                await Task.Delay(10_000, token);
                            }
                            catch (OperationCanceledException) { }
                            await Task.Delay(200); // well after the exchanger gave up on this attempt
                            try
                            {
                                _ = token.WaitHandle;
                                token.ThrowIfCancellationRequested();
                                used.TrySetResult(null);
                            }
                            catch (Exception e)
                            {
                                used.TrySetResult(e);
                            }
                            return SourceJws;
                        })
                    )
                    .FetchSourceTokenAsync()
        );
        var outcome = await used.Task;
        Assert.That(outcome, Is.InstanceOf<OperationCanceledException>(), outcome?.ToString());
    }

    [Test]
    public async Task ABlockingCancellationHandlerDoesNotHoldUpTheDeadline()
    {
        using var release = new ManualResetEventSlim();
        var started = DateTime.UtcNow;
        await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () =>
                ShortTimeoutExchanger(
                        TokenSource.Callback(async token =>
                        {
                            token.Register(() => release.Wait(10_000));
                            await Task.Delay(10_000);
                            return SourceJws;
                        })
                    )
                    .FetchSourceTokenAsync()
        );
        var elapsed = DateTime.UtcNow - started;
        release.Set();
        Assert.That(elapsed, Is.LessThan(TimeSpan.FromSeconds(2)));
    }

    [Test]
    public async Task AThrowingCancellationHandlerStaysASourceFailure()
    {
        try
        {
            await ShortTimeoutExchanger(
                    TokenSource.Callback(async token =>
                    {
                        token.Register(() => throw new InvalidOperationException("handler bug"));
                        await Task.Delay(10_000);
                        return SourceJws;
                    })
                )
                .FetchSourceTokenAsync();
            Assert.Fail("expected a failure");
        }
        catch (Exception e)
        {
            Assert.That(e, Is.TypeOf<WorkloadIdentityException>(), e.ToString());
            Assert.That(((WorkloadIdentityException)e).Category, Is.EqualTo(WorkloadIdentityErrorCategory.SourceTokenUnavailable));
        }
    }

    [Test]
    public async Task ACallbackIsCancelledAtTheDeadline()
    {
        var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () =>
                ShortTimeoutExchanger(
                        TokenSource.Callback(async token =>
                        {
                            token.Register(() => cancelled.TrySetResult(true));
                            await Task.Delay(10_000);
                            return SourceJws;
                        })
                    )
                    .FetchSourceTokenAsync()
        );
        Assert.That(await Task.WhenAny(cancelled.Task, Task.Delay(1_000)), Is.SameAs(cancelled.Task));
    }

    [Test]
    public async Task ACallerThatGivesUpDoesNotCancelTheSharedRefresh()
    {
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var manager = Manager(
            TokenSource.Callback(async _ =>
            {
                await release.Task;
                return SourceJws;
            })
        );
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        Assert.That(async () => await manager.GetAsync(cancel.Token), Throws.InstanceOf<OperationCanceledException>());
        release.SetResult(true);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    [Test]
    public async Task ACallbackThatThrowsDoesNotStickToTheNextRefresh()
    {
        var calls = 0;
        var manager = Manager(
            TokenSource.Callback(_ =>
                Interlocked.Increment(ref calls) <= 3
                    ? throw new InvalidOperationException("callback bug")
                    : Task.FromResult(SourceJws)
            )
        );
        await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => manager.GetAsync(default));
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Assert.That(calls, Is.EqualTo(4));
    }

    // --- source failures no retry can fix

    [Test]
    public async Task ASourceNoRetryCanFixIsCalledOnce()
    {
        var calls = 0;
        await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () =>
                NewExchanger(
                        TokenSource.Callback(_ =>
                        {
                            Interlocked.Increment(ref calls);
                            throw WorkloadIdentityException.SourceMisconfigured("X is unset or empty");
                        })
                    )
                    .ExchangeAsync()
        );
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(_sleeps, Is.Empty);
        Assert.That(_exchanges, Is.EqualTo(0));
    }

    [Test]
    public async Task ASourceFailureThatMayPassIsStillRetried()
    {
        var cases = new Dictionary<string, TokenSource>
        {
            ["missing file"] = TokenSource.File(Path.Combine(Dir, "missing")),
            ["non-JWS"] = Fixed("not-a-jws"),
            ["error"] = TokenSource.Callback(_ => throw new InvalidOperationException("boom")),
        };
        foreach (var c in cases)
        {
            while (_sleeps.TryDequeue(out _)) { }
            await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => NewExchanger(c.Value).ExchangeAsync());
            Assert.That(_sleeps, Has.Count.EqualTo(2), c.Key);
        }
    }

    [Test]
    public async Task AnUnsetEnvVarDoesNotWaitOutTheRetries()
    {
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.SourceTokenUnavailable,
            () => NewExchanger(TokenSource.EnvironmentVariable("WIF_TEST_UNSET")).ExchangeAsync()
        );
        Assert.That(_sleeps, Is.Empty);
        Assert.That(e.Message, Does.Contain("WIF_TEST_UNSET is unset or empty"));
    }

    // --- the exchange's retries

    [Test]
    public async Task TransientFailuresAreRetriedTwiceWithJitter()
    {
        _exchangeBody = n => n < 3 ? new Reply { Status = 503 } : ExchangeBody(n);
        Assert.That((await NewExchanger(Fixed(SourceJws)).ExchangeAsync()).AccessToken, Is.EqualTo("at-3"));
        var sleeps = _sleeps.ToList();
        Assert.That(sleeps, Has.Count.EqualTo(2));
        Assert.That(sleeps[0], Is.InRange(400, 600));
        Assert.That(sleeps[1], Is.InRange(800, 1200));
    }

    [Test]
    public async Task AThirdTransientFailureIsExchangeUnavailable()
    {
        _exchangeBody = _ => new Reply { Status = 502 };
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => NewExchanger(Fixed(SourceJws)).ExchangeAsync()
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: HTTP 502"));
        Assert.That(_exchanges, Is.EqualTo(3));
    }

    [Test]
    public async Task RateLimitsHonorRetryAfterUpToTenSeconds()
    {
        _exchangeBody = n =>
            n switch
            {
                1 => new Reply { Status = 429 }.With("Retry-After", "3"),
                2 => new Reply { Status = 429 }.With("Retry-After", "60"),
                3 => new Reply { Status = 429 },
                _ => ExchangeBody(n),
            };
        await NewExchanger(Fixed(SourceJws)).ExchangeAsync();
        var sleeps = _sleeps.ToList();
        Assert.That(sleeps, Has.Count.EqualTo(3));
        Assert.That(sleeps[0], Is.EqualTo(3_000));
        Assert.That(sleeps[1], Is.EqualTo(10_000));
        Assert.That(sleeps[2], Is.InRange(3_200, 4_800));
    }

    [Test]
    public async Task AFourthRateLimitIsExchangeUnavailable()
    {
        _exchangeBody = _ => new Reply { Status = 429 }.With("Retry-After", "0");
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => NewExchanger(Fixed(SourceJws)).ExchangeAsync()
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: rate limited (HTTP 429)"));
        Assert.That(_exchanges, Is.EqualTo(4));
    }

    // --- the exchange response

    [Test]
    public async Task A200WithoutScopeIsAccepted()
    {
        _exchangeBody = _ =>
            Reply.Json(200, "{\"access_token\":\"at\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}");
        var result = await NewExchanger(Fixed(SourceJws)).ExchangeAsync();
        Assert.That(result.AccessToken, Is.EqualTo("at"));
        Assert.That(result.Scope, Is.EqualTo(""));
    }

    [Test]
    public async Task A200WithAMissingOrNonStringRequiredFieldIsMalformed()
    {
        foreach (
            var body in new[]
            {
                "{\"access_token\":\"at\",\"expires_in\":60,\"token_type\":\"Bearer\"}",
                "{\"access_token\":\"at\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":null}",
                "{\"access_token\":\"at\",\"expires_in\":60,\"issued_token_type\":{},\"token_type\":\"Bearer\"}",
                "{\"access_token\":\"at\",\"expires_in\":60,\"issued_token_type\":\"\",\"token_type\":\"Bearer\"}",
                "{\"access_token\":\"at\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":1}",
                "{\"access_token\":\"at\",\"expires_in\":0,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}",
                "{\"access_token\":\"\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}",
                "[]",
            }
        )
        {
            _exchangeBody = _ => Reply.Json(200, body);
            var e = await ExpectWif(
                WorkloadIdentityErrorCategory.ExchangeUnavailable,
                () => NewExchanger(Fixed(SourceJws)).ExchangeAsync()
            );
            Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: malformed 200 response"), body);
        }
    }

    [Test]
    public async Task ASourceTokenTheExchangeEchoesBackIsRedacted()
    {
        _exchangeBody = _ =>
            Reply.Json(400, "{\"error\":\"invalid_grant\",\"error_description\":\"bad token " + SourceJws + "\"}");
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeRejected,
            () => NewExchanger(Fixed(SourceJws)).ExchangeAsync()
        );
        Assert.That(e.Message, Does.Not.Contain(SourceJws));
        Assert.That(e.OAuthErrorDescription, Does.Not.Contain(SourceJws));
        Assert.That(
            e.Message,
            Is.EqualTo(
                "ElevenLabs WIF token exchange rejected (invalid_grant): bad token [redacted] Source token: iss=issuer aud=None sub=workload"
            )
        );
        Assert.That(e.OAuthError, Is.EqualTo("invalid_grant"));
    }

    [Test]
    public async Task AnyOtherStatusIsExchangeUnavailableAtOnce()
    {
        _exchangeBody = _ => new Reply { Status = 403 };
        var e = await ExpectWif(
            WorkloadIdentityErrorCategory.ExchangeUnavailable,
            () => NewExchanger(Fixed(SourceJws)).ExchangeAsync()
        );
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF exchange_unavailable: HTTP 403"));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    // --- URLs and hosts from the environment

    [Test]
    public async Task EnvironmentUrlsAreValidatedBeforeAnyRequest()
    {
        var port = ":" + _server.Port;
        var aws = new Dictionary<string, string>
        {
            ["AWS_REGION"] = "us-east-1",
            ["AWS_ACCESS_KEY_ID"] = "k",
            ["AWS_SECRET_ACCESS_KEY"] = "s",
        };
        var cases = new (string Name, Dictionary<string, string> Vars, TokenSource Source)[]
        {
            (
                "plain http github request URL",
                new() { ["ACTIONS_ID_TOKEN_REQUEST_URL"] = "http://example.com" + port, ["ACTIONS_ID_TOKEN_REQUEST_TOKEN"] = "t" },
                TokenSource.GitHubActions("a")
            ),
            ("gce metadata host with a path", new() { ["GCE_METADATA_HOST"] = "127.0.0.1" + port + "/x" }, TokenSource.Gcp("a")),
            ("gce metadata host with user info", new() { ["GCE_METADATA_HOST"] = "evil@127.0.0.1" + port }, TokenSource.Gcp("a")),
            ("gce metadata host with a space", new() { ["GCE_METADATA_HOST"] = "a b" }, TokenSource.Gcp("a")),
            (
                "azure override that is not a URL",
                new() { ["AZURE_POD_IDENTITY_AUTHORITY_HOST"] = "127.0.0.1" + port },
                TokenSource.Azure("a")
            ),
            (
                "azure override with another scheme",
                new() { ["AZURE_POD_IDENTITY_AUTHORITY_HOST"] = "localhost" + port },
                TokenSource.Azure("a")
            ),
            (
                "plain http sts endpoint",
                new(aws) { ["AWS_ENDPOINT_URL_STS"] = "http://sts.example.com" + port },
                TokenSource.Aws("a")
            ),
            (
                "sts endpoint with a query",
                new(aws) { ["AWS_ENDPOINT_URL_STS"] = _server.Url + "?x=1" },
                TokenSource.Aws("a")
            ),
        };
        foreach (var c in cases)
        {
            EnvVars.Clear();
            foreach (var v in c.Vars)
            {
                EnvVars[v.Key] = v.Value;
            }
            var e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(c.Source));
            Assert.That(e.IsPermanent, Is.True, c.Name);
        }
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task ASourceAnswerIsCappedAsItIsReadNotAfterBuffering()
    {
        // Over the 64 KB cap, and never finished: buffering the whole answer would wait out the 5 s timeout.
        _sources = _ => new Reply
        {
            Body = new string('a', SourceHttp.MaxSourceAnswerBytes + 4096),
            StallAfterBody = TimeSpan.FromSeconds(30),
        };
        EnvVars["GCE_METADATA_HOST"] = HostPort;
        var started = DateTime.UtcNow;
        var e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.Gcp("aud")));
        Assert.That(e.Message, Does.Not.Contain("timed out"));
        Assert.That(DateTime.UtcNow - started, Is.LessThan(TimeSpan.FromSeconds(3)));
    }

    [Test]
    public async Task AGceMetadataHostWithAPortIsUsed()
    {
        _sources = r =>
            r.Header("Metadata-Flavor") == "Google" && r.Query.Contains("audience=aud") && r.Query.Contains("format=full")
                ? new Reply { Body = SourceJws }
                : new Reply { Status = 400 };
        EnvVars["GCE_METADATA_HOST"] = HostPort;
        Assert.That(await Fetch(TokenSource.Gcp("aud")), Is.EqualTo(SourceJws));
    }

    // --- platforms the cloud sources do not cover

    [Test]
    public async Task AnIrsaPodFailsAtOnceInsteadOfSigningAsTheNodeRole()
    {
        EnvVars["AWS_EC2_METADATA_SERVICE_ENDPOINT"] = _server.Url;
        EnvVars["AWS_WEB_IDENTITY_TOKEN_FILE"] = "/var/run/secrets/eks.amazonaws.com/serviceaccount/token";
        var e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.Aws("a")));
        Assert.That(e.IsPermanent, Is.True);
        Assert.That(e.Message, Does.Contain("use a file source"));
        Assert.That(_server.Count, Is.EqualTo(0));
    }

    [Test]
    public void ExplicitCredentialsStillWinNextToAnIrsaTokenFile()
    {
        EnvVars["AWS_WEB_IDENTITY_TOKEN_FILE"] = "/token";
        EnvVars["AWS_ACCESS_KEY_ID"] = "k";
        EnvVars["AWS_SECRET_ACCESS_KEY"] = "s";
        Assert.DoesNotThrow(AwsSource.RejectIrsa);
    }

    [Test]
    public async Task AppServiceFailsAtOnce()
    {
        EnvVars["IDENTITY_ENDPOINT"] = "http://127.0.0.1:41741/msi/token";
        var e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.Azure("a")));
        Assert.That(e.IsPermanent, Is.True);
        Assert.That(e.Message, Does.Contain("use a callback source"));
    }

    [Test]
    public async Task AnExplicitImdsHostIsStillCalled()
    {
        _sources = _ => new Reply { Body = "{\"access_token\":\"" + SourceJws + "\"}" };
        EnvVars["IDENTITY_ENDPOINT"] = "http://127.0.0.1:41741/msi/token";
        EnvVars["AZURE_POD_IDENTITY_AUTHORITY_HOST"] = _server.Url;
        Assert.That(await Fetch(TokenSource.Azure("a")), Is.EqualTo(SourceJws));
    }

    // --- AWS container credentials

    [Test]
    public void ARelativeUriIsAPathOnTheEcsAgent() =>
        Assert.That(
            AwsSource.ContainerRelativeUrl("/v2/credentials/abc").ToString(),
            Is.EqualTo("http://169.254.170.2/v2/credentials/abc")
        );

    [Test]
    public void ARelativeUriThatCouldMoveTheHostIsRejected()
    {
        foreach (var relative in new[] { "", "creds", "@evil.example/creds", ":8080/creds", ".evil.example/creds", "evil.example/creds" })
        {
            Assert.Throws<WorkloadIdentityException>(() => AwsSource.ContainerRelativeUrl(relative), relative);
        }
    }

    [Test]
    public void AFullUriMayBeHttpsLoopbackOrAContainerAddress()
    {
        foreach (
            var uri in new[]
            {
                "https://creds.example/x",
                "http://127.0.0.1:9000/x",
                "http://localhost/x",
                "http://[::1]/x",
                "http://169.254.170.2/x",
                "http://169.254.170.23/v1/credentials",
                "http://[fd00:ec2::23]/v1/credentials",
            }
        )
        {
            Assert.DoesNotThrow(() => AwsSource.RequireContainerUri(uri), uri);
        }
    }

    [Test]
    public void AnyOtherFullUriIsRejected()
    {
        foreach (
            var uri in new[]
            {
                "http://creds.example/x",
                "http://169.254.169.254/x",
                "ftp://127.0.0.1/x",
                "/relative",
                "http://127.0.0.1.evil.example/x",
            }
        )
        {
            Assert.Throws<WorkloadIdentityException>(() => AwsSource.RequireContainerUri(uri), uri);
        }
    }

    [Test]
    public void TheAuthorizationTokenFileWinsOverTheEnv()
    {
        var path = Path.Combine(Dir, "token");
        File.WriteAllText(path, "from-file\n");
        EnvVars["AWS_CONTAINER_AUTHORIZATION_TOKEN_FILE"] = path;
        EnvVars["AWS_CONTAINER_AUTHORIZATION_TOKEN"] = "from-env";
        Assert.That(AwsSource.ContainerAuthorization(), Is.EqualTo("from-file"));
    }

    [Test]
    public void AnUnusableAuthorizationTokenFileIsRejected()
    {
        var empty = Path.Combine(Dir, "empty");
        var large = Path.Combine(Dir, "large");
        File.WriteAllText(empty, " \n");
        File.WriteAllText(large, new string('a', SourceHttp.MaxSourceTokenBytes + 1));
        foreach (var path in new[] { empty, large, Path.Combine(Dir, "missing") })
        {
            EnvVars.Clear();
            EnvVars["AWS_CONTAINER_AUTHORIZATION_TOKEN_FILE"] = path;
            Assert.Throws<WorkloadIdentityException>(() => AwsSource.ContainerAuthorization(), Path.GetFileName(path));
        }
    }

    // --- the WIF clock

    private static void FakeClocks(params double[][] readings)
    {
        var mono = 0;
        var wall = 0;
        WifClock.NanoTime = () => (long)(readings[mono++][0] * 1e9);
        WifClock.WallMillis = () => (long)(readings[wall++][1] * 1e3);
        WifClock.Reset();
    }

    [Test]
    public void TakesTheLargerStepOfTheTwoClocksAndNeverGoesBack()
    {
        FakeClocks(
            [100, 5000],
            [101, 5600], // Suspended: the monotonic clock stood still while the wall clock moved.
            [102, 4000], // The wall clock was set back.
            [102, 4000]
        );
        var got = Enumerable.Range(0, 4).Select(_ => WifClock.SuspendAwareNow()).ToArray();
        Assert.That(got, Is.EqualTo(new double[] { 100, 700, 701, 701 }));
    }

    [Test]
    public void SubMillisecondPollingDoesNotSpeedTheClockUp()
    {
        // Both clocks run at real speed; the wall clock only ticks in whole milliseconds. Read every 100 µs for 1 s.
        long nanos = 5_000_000_000L;
        WifClock.NanoTime = () => nanos;
        WifClock.WallMillis = () => 1_700_000_000_000L + (nanos - 5_000_000_000L) / 1_000_000L;
        WifClock.Reset();
        var start = WifClock.SuspendAwareNow();
        var end = start;
        for (var i = 0; i < 10_000; i++)
        {
            nanos += 100_000;
            end = WifClock.SuspendAwareNow();
        }
        Assert.That(end - start, Is.EqualTo(1.0).Within(0.002));
    }

    [Test]
    public void ASuspendAfterASetBackIsStillSeen()
    {
        FakeClocks(
            [100, 5000],
            [101, 3000], // The wall clock was set back by 2001 s.
            [102, 3601] // Then the host slept for 10 minutes.
        );
        WifClock.SuspendAwareNow();
        Assert.That(WifClock.SuspendAwareNow(), Is.EqualTo(101));
        Assert.That(WifClock.SuspendAwareNow(), Is.EqualTo(702));
    }

    [Test]
    public async Task ATokenIsRefreshedAfterTheHostWasSuspendedPastItsExpiry()
    {
        long nanos = 0;
        long wall = 1_000_000;
        WifClock.NanoTime = () => Interlocked.Read(ref nanos);
        WifClock.WallMillis = () => Interlocked.Read(ref wall);
        WifClock.Reset();
        var manager = Manager(Fixed(SourceJws));
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        // Suspended for 1 h 10 min: the monotonic clock moved 1 s, the wall clock 4200 s.
        Interlocked.Exchange(ref nanos, 1_000_000_000L);
        Interlocked.Exchange(ref wall, 5_200_000);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-2"));
        Assert.That(_exchanges, Is.EqualTo(2));
    }

    [Test]
    public async Task ASlowSourceDoesNotEatIntoTheNewTokensLifetime()
    {
        Clock(1000);
        _exchangeBody = n =>
            Reply.Json(200, "{\"access_token\":\"at-" + n + "\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}");
        var calls = 0;
        var manager = Manager(
            TokenSource.Callback(_ =>
            {
                if (Interlocked.Increment(ref calls) == 1)
                {
                    Clock(1100); // The fetch took longer than the token will live.
                }
                return Task.FromResult(SourceJws);
            })
        );
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Assert.That(_exchanges, Is.EqualTo(1));
        // Sent at 1100 with expires_in 60: at 1129 it has 31 s left, past the 30 s margin. Counted from the start
        // of the refresh it would have expired at 1060.
        Clock(1129);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    [Test]
    public async Task ATokenThatExpiresInFlightIsExchangeUnavailable()
    {
        Clock(1000);
        _exchangeBody = n =>
        {
            Clock(1120); // The answer took longer than the token lives.
            return Reply.Json(200, "{\"access_token\":\"at-" + n + "\",\"expires_in\":60,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}");
        };
        var manager = Manager(Fixed(SourceJws));
        var e = await ExpectWif(WorkloadIdentityErrorCategory.ExchangeUnavailable, () => manager.GetAsync(default));
        Assert.That(e.Message, Does.EndWith("the issued token expired before it could be used"));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    [Test]
    public async Task TheTestClockWarningGoesThroughTheClientLogger()
    {
        Clock(1000);
        var manager = Manager(Fixed(SourceJws));
        await manager.GetAsync(default);
        await manager.GetAsync(default);
        Assert.That(
            Logs.All.Count(l => l.StartsWith("warn ElevenLabs WIF test clock active")),
            Is.EqualTo(1),
            string.Join("\n", Logs.All)
        );
    }

    // --- token lifetime

    [Test]
    public async Task ATokenIsReusedUntilTheMarginThenRefreshed()
    {
        Clock(1000);
        var manager = Manager(Fixed(SourceJws));
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Clock(1000 + 3299);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Clock(1000 + 3301);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-2"));
    }

    [Test]
    public async Task AShortTokenRefreshesAtHalfItsLifetime()
    {
        Clock(1000);
        _exchangeBody = n =>
            Reply.Json(200, "{\"access_token\":\"at-" + n + "\",\"expires_in\":100,\"issued_token_type\":\"x\",\"token_type\":\"Bearer\"}");
        var manager = Manager(Fixed(SourceJws));
        await manager.GetAsync(default);
        Clock(1049);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Clock(1051);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-2"));
    }

    [Test]
    public async Task AFailedRefreshKeepsATokenAboveTheFloorAndFailsBelowIt()
    {
        Clock(1000);
        var manager = Manager(Fixed(SourceJws));
        await manager.GetAsync(default);
        _exchangeBody = _ => Reply.Json(400, "{\"error\":\"invalid_grant\"}");
        Clock(1000 + 3600 - 11);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-1"));
        Assert.That(
            Logs.All,
            Does.Contain("warn ElevenLabs WIF token refresh failed (exchange_rejected); using the current token")
        );
        Clock(1000 + 3600 - 9);
        await ExpectWif(WorkloadIdentityErrorCategory.ExchangeRejected, () => manager.GetAsync(default));
    }

    [Test]
    public async Task ParallelCallersShareOneRefresh()
    {
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var manager = Manager(
            TokenSource.Callback(async _ =>
            {
                await release.Task;
                return SourceJws;
            })
        );
        var callers = Enumerable.Range(0, 8).Select(_ => Task.Run(() => manager.GetAsync(default))).ToArray();
        await Task.Delay(100);
        release.SetResult(true);
        Assert.That(await Task.WhenAll(callers), Is.EqualTo(Enumerable.Repeat("at-1", 8)));
        Assert.That(_exchanges, Is.EqualTo(1));
    }

    [Test]
    public async Task InvalidateDropsOnlyTheRejectedToken()
    {
        var manager = Manager(Fixed(SourceJws));
        var first = await manager.GetAsync(default);
        manager.Invalidate("some-older-token");
        Assert.That(await manager.GetAsync(default), Is.EqualTo(first));
        manager.Invalidate(first);
        Assert.That(await manager.GetAsync(default), Is.EqualTo("at-2"));
    }

    // --- configuration

    [Test]
    public void ConfigRulesMatchTheOtherSdks()
    {
        const string b =
            "\"type\":\"elevenlabs_workload_identity_federation\",\"pool\":\"urn:elevenlabs-xi:workload_identity_federation:p\",\"resource\":\"urn:elevenlabs-xi:api_key:k\"";
        var cases = new Dictionary<string, string>
        {
            ["{" + b + ",\"version\":1,\"token_source\":{\"type\":\"env\",\"name\":\"X\"},\"extra\":1}"] = "unknown field config.extra",
            ["{" + b + ",\"version\":2,\"token_source\":{\"type\":\"env\",\"name\":\"X\"}}"] = "version must be 1",
            ["{" + b + ",\"version\":1,\"token_source\":{\"type\":\"env\",\"name\":\"X\",\"path\":\"p\"}}"] =
                "unknown field token_source.path",
            ["{" + b + ",\"version\":1,\"token_source\":{\"type\":\"k8s\"}}"] =
                "token_source.type must be one of aws, azure, env, file, gcp, github_actions",
            ["{" + b + ",\"version\":1,\"token_source\":{\"type\":\"file\",\"path\":\"t\",\"format\":\"json\"}}"] =
                "token_source.json_field is required",
            ["{" + b + ",\"version\":1,\"scope\":\"\",\"token_source\":{\"type\":\"env\",\"name\":\"X\"}}"] =
                "scope must be a non-empty string",
            ["[]"] = "the config must be a JSON object",
            ["{"] = "the config is not valid JSON",
            ["{\"type\":\"elevenlabs_workload_identity_federation\",\"version\":1,\"pool\":\"urn:x\",\"resource\":\"urn:elevenlabs-xi:api_key:k\",\"token_source\":{\"type\":\"env\",\"name\":\"X\"}}"] =
                "pool must start with urn:elevenlabs-xi:workload_identity_federation:",
        };
        foreach (var c in cases)
        {
            var e = ExpectWif(WorkloadIdentityErrorCategory.ConfigInvalid, () => WorkloadIdentityCredentials.FromConfig(c.Key));
            Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF config_invalid: " + c.Value));
        }
    }

    [Test]
    public void AValidConfigParses()
    {
        var credentials = WorkloadIdentityCredentials.FromConfig(
            "{\"type\":\"elevenlabs_workload_identity_federation\",\"version\":1,\"pool\":\""
                + Pool
                + "\",\"resource\":\""
                + Resource
                + "\",\"scope\":\"text_to_speech speech_to_text\",\"token_source\":{\"type\":\"azure\",\"client_id\":\"c\"}}"
        );
        Assert.That(credentials.Pool, Is.EqualTo(Pool));
        Assert.That(credentials.Resource, Is.EqualTo(Resource));
        Assert.That(credentials.Scope, Is.EqualTo("text_to_speech speech_to_text"));
        var source = (AzureSource)credentials.TokenSource;
        Assert.That(source.Audience, Is.EqualTo(Pool));
        Assert.That(source.ClientId, Is.EqualTo("c"));
    }

    [Test]
    public void ARelativeFilePathIsRelativeToTheConfigFile()
    {
        var path = Path.Combine(Dir, "wif.json");
        File.WriteAllText(
            path,
            "{\"type\":\"elevenlabs_workload_identity_federation\",\"version\":1,"
                + "\"pool\":\"urn:elevenlabs-xi:workload_identity_federation:p\",\"resource\":\"urn:elevenlabs-xi:api_key:k\","
                + "\"token_source\":{\"type\":\"file\",\"path\":\"token\"}}"
        );
        var source = (FileSource)WorkloadIdentityCredentials.FromFile(path).TokenSource;
        Assert.That(source.Path, Is.EqualTo(Path.Combine(Path.GetFullPath(Dir), "token")));
    }

    [Test]
    public void AMissingConfigFileIsConfigInvalidWithoutItsContents()
    {
        var path = Path.Combine(Dir, "missing.json");
        var e = ExpectWif(WorkloadIdentityErrorCategory.ConfigInvalid, () => WorkloadIdentityCredentials.FromFile(path));
        Assert.That(e.Message, Is.EqualTo("ElevenLabs WIF config_invalid: cannot read " + path + ": no such file or directory"));
    }

    [Test]
    public void ABuiltInSourceWithoutAnAudienceUsesThePool()
    {
        var source = TokenSource.Gcp();
        var credentials = Credentials(source);
        Assert.That(((GcpSource)credentials.TokenSource).Audience, Is.EqualTo(Pool));
        Assert.That(((GcpSource)source).Audience, Is.Null);
    }

    [Test]
    public async Task FileSourcesReadTextAndJson()
    {
        var text = Path.Combine(Dir, "text");
        var json = Path.Combine(Dir, "json");
        File.WriteAllText(text, SourceJws + "\n");
        File.WriteAllText(json, "{\"id_token\":\"" + SourceJws + "\"}");
        Assert.That(await Fetch(TokenSource.File(text)), Is.EqualTo(SourceJws));
        Assert.That(await Fetch(TokenSource.JsonFile(json, "id_token")), Is.EqualTo(SourceJws));
        var e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.JsonFile(json, "other")));
        Assert.That(e.Message, Does.EndWith("has no string field other"));
        File.WriteAllText(text, new string('a', SourceHttp.MaxSourceTokenBytes + 1));
        e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.File(text)));
        Assert.That(e.Message, Does.EndWith("is over 16 KB"));
        e = await ExpectWif(WorkloadIdentityErrorCategory.SourceTokenUnavailable, () => Fetch(TokenSource.File(Dir)));
        Assert.That(e.Message, Does.EndWith("is not a regular file"));
    }

    [Test]
    public void OnlyASingleCompactJwsIsAccepted()
    {
        foreach (var bad in new[] { "a.b", "a.b.c.d", "a..c", "a.b.c=", "a+b.c.d", "abcde.b.c" })
        {
            Assert.Throws<WorkloadIdentityException>(() => SourceHttp.CheckJws("x", bad), bad);
        }
        Assert.That(SourceHttp.CheckJws("x", "  " + SourceJws + "\n"), Is.EqualTo(SourceJws));
    }

    // --- proxies

    [Test]
    public void MetadataRequestsSkipTheProxyAndInternetOnesKeepIt()
    {
        Assert.That(SourceHttp.MetadataHandler.UseProxy, Is.False);
        Assert.That(SourceHttp.InternetHandler.UseProxy, Is.True);
        Assert.That(SourceHttp.InternetHandler.AllowAutoRedirect, Is.False);
        Assert.That(SourceHttp.MetadataHandler.AllowAutoRedirect, Is.False);
    }

    [Test]
    public async Task EveryCloudSourceFetchesFromItsEndpoints()
    {
        _sources = r =>
            r.Path switch
            {
                "/latest/api/token" => new Reply { Body = "imds-token" },
                "/latest/meta-data/placement/region" => new Reply { Body = "us-east-1" },
                "/latest/meta-data/iam/security-credentials/" => new Reply { Body = "role" },
                "/latest/meta-data/iam/security-credentials/role" or "/ecs/credentials" => new Reply
                {
                    Body = "{\"AccessKeyId\":\"k\",\"SecretAccessKey\":\"s\",\"Token\":\"t\"}",
                },
                "/sts" => new Reply
                {
                    Body =
                        "<GetWebIdentityTokenResponse><GetWebIdentityTokenResult><WebIdentityToken>"
                        + SourceJws
                        + "</WebIdentityToken></GetWebIdentityTokenResult></GetWebIdentityTokenResponse>",
                },
                "/metadata/identity/oauth2/token" => new Reply { Body = "{\"access_token\":\"" + SourceJws + "\"}" },
                "/github" => new Reply { Body = "{\"value\":\"" + SourceJws + "\"}" },
                _ => new Reply { Body = SourceJws },
            };
        EnvVars["GCE_METADATA_HOST"] = HostPort;
        EnvVars["AZURE_POD_IDENTITY_AUTHORITY_HOST"] = _server.Url;
        EnvVars["ACTIONS_ID_TOKEN_REQUEST_URL"] = _server.Url + "github";
        EnvVars["ACTIONS_ID_TOKEN_REQUEST_TOKEN"] = "request-token";
        EnvVars["AWS_EC2_METADATA_SERVICE_ENDPOINT"] = _server.Url;
        EnvVars["AWS_ENDPOINT_URL_STS"] = _server.Url + "sts";
        foreach (var source in new[] { TokenSource.Gcp("a"), TokenSource.Azure("a"), TokenSource.GitHubActions("a"), TokenSource.Aws("a") })
        {
            Assert.That(await Fetch(source), Is.EqualTo(SourceJws), source.Describe());
        }
        EnvVars["AWS_CONTAINER_CREDENTIALS_FULL_URI"] = _server.Url + "ecs/credentials";
        EnvVars["AWS_REGION"] = "us-east-1";
        Assert.That(await Fetch(TokenSource.Aws("a")), Is.EqualTo(SourceJws));

        var requests = _server.All;
        Assert.That(
            requests.Select(r => r.Method + " " + r.Path),
            Is.EqualTo(
                new[]
                {
                    "GET /computeMetadata/v1/instance/service-accounts/default/identity",
                    "GET /metadata/identity/oauth2/token",
                    "GET /github",
                    "PUT /latest/api/token",
                    "GET /latest/meta-data/placement/region",
                    "GET /latest/meta-data/iam/security-credentials/",
                    "GET /latest/meta-data/iam/security-credentials/role",
                    "POST /sts",
                    "GET /ecs/credentials",
                    "POST /sts",
                }
            )
        );
        Assert.That(requests[2].Header("Authorization"), Is.EqualTo("Bearer request-token"));
        Assert.That(requests[2].Query, Does.Contain("audience=a"));
        Assert.That(requests[1].Header("Metadata"), Is.EqualTo("true"));
        var sts = requests[7];
        Assert.That(sts.Header("Authorization"), Does.StartWith("AWS4-HMAC-SHA256 Credential=k/"));
        Assert.That(sts.Header("X-Amz-Security-Token"), Is.EqualTo("t"));
        Assert.That(sts.Header("Content-Type"), Is.EqualTo("application/x-www-form-urlencoded; charset=utf-8"));
        Assert.That(sts.Body, Does.Contain("Action=GetWebIdentityToken"));
    }

    [Test]
    public void SigV4MatchesAKnownSignature()
    {
        // Reference values computed independently with Python's hmac/hashlib for this exact request.
        var request = new HttpRequestMessage(HttpMethod.Post, "https://sts.us-east-1.amazonaws.com/");
        var body = System.Text.Encoding.UTF8.GetBytes("Action=GetWebIdentityToken");
        AwsSource.Sign(
            request,
            new Uri("https://sts.us-east-1.amazonaws.com/"),
            body,
            new AwsSource.Credentials("AKID", "secret", null),
            "us-east-1",
            new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero)
        );
        Assert.That(request.Headers.GetValues("x-amz-date").Single(), Is.EqualTo("20260102T030405Z"));
        Assert.That(
            request.Headers.GetValues("Authorization").Single(),
            Is.EqualTo(
                "AWS4-HMAC-SHA256 Credential=AKID/20260102/us-east-1/sts/aws4_request, SignedHeaders=content-type;host;x-amz-date, Signature="
                    + SigV4Reference
            )
        );
    }

    private const string SigV4Reference = "2227d7e78f37aa990595ffbfc3ec13f7f539e487243948eb3f716e0ea9d2acce";

    [Test]
    public void StsAnswersAreParsedSafely()
    {
        Assert.That(
            AwsSource.WebIdentityToken(System.Text.Encoding.UTF8.GetBytes("<a><WebIdentityToken>t.o.k</WebIdentityToken></a>")),
            Is.EqualTo("t.o.k")
        );
        var notXml = Assert.Throws<WorkloadIdentityException>(() => AwsSource.WebIdentityToken(System.Text.Encoding.UTF8.GetBytes("hello")))!;
        Assert.That(notXml.Message, Does.EndWith("STS response is not XML"));
        var missing = Assert.Throws<WorkloadIdentityException>(() => AwsSource.WebIdentityToken(System.Text.Encoding.UTF8.GetBytes("<a><b/></a>")))!;
        Assert.That(missing.Message, Does.EndWith("STS response has no WebIdentityToken"));
        Assert.Throws<WorkloadIdentityException>(() =>
            AwsSource.WebIdentityToken(
                System.Text.Encoding.UTF8.GetBytes("<!DOCTYPE a [<!ENTITY x \"t.o.k\">]><a><WebIdentityToken>&x;</WebIdentityToken></a>")
            )
        );
    }

    // --- Find

    [Test]
    public void FindVisitsNestedAggregatesOnce()
    {
        Exception nested = new InvalidOperationException("not WIF");
        for (var i = 0; i < 26; i++)
        {
            nested = new AggregateException(nested);
        }
        var timer = global::System.Diagnostics.Stopwatch.StartNew();
        Assert.That(WorkloadIdentityException.Find(nested), Is.Null);
        Assert.That(timer.Elapsed, Is.LessThan(TimeSpan.FromMilliseconds(500)));
    }

    [Test]
    public void FindStillReachesEveryBranch()
    {
        var wif = WorkloadIdentityException.ExchangeUnavailable("x");
        Assert.That(WorkloadIdentityException.Find(wif), Is.SameAs(wif));
        Assert.That(WorkloadIdentityException.Find(new InvalidOperationException("outer", wif)), Is.SameAs(wif));
        Assert.That(
            WorkloadIdentityException.Find(new AggregateException(new InvalidOperationException("first"), wif)),
            Is.SameAs(wif)
        );
        Assert.That(
            WorkloadIdentityException.Find(
                new AggregateException(new AggregateException(new InvalidOperationException("wrapped", wif)))
            ),
            Is.SameAs(wif)
        );
        Assert.That(WorkloadIdentityException.Find(null), Is.Null);
    }

    // --- auth_error over WebSocket

    [Test]
    public void TheWatcherFindsAuthError() =>
        Assert.That(WifHandshake.IsAuthError("{\"message_type\": \"auth_error\", \"error\": \"You must be authenticated.\"}"), Is.True);

    [Test]
    public void TheWatcherIgnoresWhatIsNotAnAuthError()
    {
        foreach (
            var text in new[]
            {
                "{\"message_type\":\"partial_transcript\",\"text\":\"auth_error\"}",
                "{\"message_type\":\"auth_error\",\"pad\":\"" + new string('x', 8 * 1024) + "\"}",
                "not json auth_error",
                "{\"message_type\":[\"auth_error\"]}",
            }
        )
        {
            Assert.That(WifHandshake.IsAuthError(text), Is.False, text.Length > 80 ? "oversized" : text);
        }
    }
}
