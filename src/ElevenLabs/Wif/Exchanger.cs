using System.Globalization;
using System.Text;
using System.Text.Json;

namespace ElevenLabs.Wif;

/// <summary>POSTs to /v1/oidc/token with the spec's retries. Safe for concurrent use.</summary>
internal sealed class Exchanger
{
    internal const string GrantType = "urn:ietf:params:oauth:grant-type:token-exchange";
    internal const string SubjectTokenType = "urn:ietf:params:oauth:token-type:jwt";
    internal static readonly TimeSpan ExchangeTimeout = TimeSpan.FromSeconds(10);
    internal const double MaxRetryAfterMs = 10_000;
    internal const double Jitter = 0.2;
    internal const int MaxExchangeBody = 1 << 20;
    internal static readonly long[] TransientWaitsMs = [500, 1_000];
    internal static readonly long[] RateLimitWaitsMs = [1_000, 2_000, 4_000];

    [ThreadStatic]
    private static Random? _random;

    internal sealed class Result(string accessToken, double expiresIn, string scope)
    {
        internal string AccessToken { get; } = accessToken;
        internal double ExpiresIn { get; } = expiresIn;
        internal string Scope { get; } = scope;

        /// <summary>
        /// The WIF clock when the successful request was sent, after the source fetch and earlier attempts;
        /// expires_in counts from no earlier than that.
        /// </summary>
        internal double SentAt { get; set; }
    }

    private readonly Uri _url;
    private readonly string _pool;
    private readonly string _resource;
    private readonly string? _scope;
    private readonly TokenSource _source;
    private readonly HttpMessageInvoker _transport;

    /// <summary>Waits between attempts; tests record instead.</summary>
    internal Func<long, Task> Sleep = ms => Task.Delay(TimeSpan.FromMilliseconds(ms));

    /// <summary>How long a callback source may take; tests shorten it.</summary>
    internal TimeSpan CallbackTimeout = TokenSource.CallbackTimeout;

    /// <summary>
    /// Sends through <paramref name="transport"/>, the handler API requests use below WIF and the SDK's
    /// retries: reaching the API may need the caller's TLS roots, client certificate or proxy.
    /// </summary>
    internal Exchanger(Uri baseUrl, WorkloadIdentityCredentials credentials, HttpMessageInvoker transport)
    {
        _url = new UriBuilder(baseUrl)
        {
            Path = baseUrl.AbsolutePath.TrimEnd('/') + "/v1/oidc/token",
            Query = "",
            Fragment = "",
        }.Uri;
        _pool = credentials.Pool;
        _resource = credentials.Resource;
        _scope = credentials.Scope;
        _source = credentials.TokenSource;
        _transport = transport;
    }

    private sealed class Outcome
    {
        internal Result? Success;
        internal WorkloadIdentityException? Transient;
        internal bool RateLimited;
        internal double? RetryAfterMs;
    }

    internal async Task<Result> ExchangeAsync()
    {
        var transientRetries = 0;
        var rateLimitRetries = 0;
        while (true)
        {
            var outcome = await AttemptAsync().ConfigureAwait(false);
            if (outcome.Success != null)
            {
                return outcome.Success;
            }
            long wait;
            if (outcome.RateLimited)
            {
                if (rateLimitRetries >= RateLimitWaitsMs.Length)
                {
                    throw WorkloadIdentityException.ExchangeUnavailable("rate limited (HTTP 429)");
                }
                wait = outcome.RetryAfterMs.HasValue
                    ? (long)outcome.RetryAfterMs.Value
                    : WithJitter(RateLimitWaitsMs[rateLimitRetries]);
                rateLimitRetries++;
            }
            else
            {
                if (transientRetries >= TransientWaitsMs.Length)
                {
                    throw outcome.Transient!;
                }
                wait = WithJitter(TransientWaitsMs[transientRetries]);
                transientRetries++;
            }
            await Sleep(wait).ConfigureAwait(false);
        }
    }

    private async Task<Outcome> AttemptAsync()
    {
        string subjectToken;
        try
        {
            subjectToken = await FetchSourceTokenAsync().ConfigureAwait(false);
        }
        catch (WorkloadIdentityException e) when (!e.IsPermanent)
        {
            return new Outcome { Transient = e };
        }

        var form = new List<KeyValuePair<string, string>>
        {
            new("grant_type", GrantType),
            new("subject_token", subjectToken),
            new("subject_token_type", SubjectTokenType),
            new("audience", _pool),
            new("resource", _resource),
        };
        if (_scope != null)
        {
            form.Add(new("scope", _scope));
        }
        using var request = new HttpRequestMessage(HttpMethod.Post, _url)
        {
            Content = new OneShotContent(form),
        };
        var sentAt = WifClock.Now();
        int status;
        byte[] body;
        double? retryAfter;
        using (var timeout = new CancellationTokenSource(ExchangeTimeout))
        {
            try
            {
                // An HttpClient would download the whole body before returning; the limit below must apply first.
                using var response = await (
                    _transport is HttpClient client
                        ? client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token)
                        : _transport.SendAsync(request, timeout.Token)
                ).ConfigureAwait(false);
                // A caller's client may follow redirects, which can't be turned off: refuse an answer from
                // anywhere but the exchange endpoint.
                if (response.RequestMessage?.RequestUri is { } answered && answered != _url)
                {
                    throw WorkloadIdentityException.ExchangeUnavailable("the exchange was redirected");
                }
                status = (int)response.StatusCode;
                retryAfter = RetryAfterMs(
                    response.Headers.TryGetValues("Retry-After", out var values)
                        ? values.FirstOrDefault()
                        : null
                );
                using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                body = await Files
                    .ReadAtMostAsync(stream, MaxExchangeBody, timeout.Token)
                    .ConfigureAwait(false);
            }
            catch (WorkloadIdentityException)
            {
                throw;
            }
            catch (Exception e) when (OneShotContent.WasReplayed(e))
            {
                // A caller's client followed a 307/308 and tried to send the body again; it never left.
                throw WorkloadIdentityException.ExchangeUnavailable("the exchange was redirected");
            }
            catch (Exception e)
            {
                // Names the kind of failure only: transport errors carry URLs, which must not reach messages.
                return new Outcome
                {
                    Transient = WorkloadIdentityException.ExchangeUnavailable(
                        e is OperationCanceledException ? "timed out" : "request failed"
                    ),
                };
            }
        }

        switch (status)
        {
            case 200:
                var result = ParseSuccess(body);
                result.SentAt = sentAt;
                return new Outcome { Success = result };
            case 400:
                throw Rejected(body, subjectToken);
            case 429:
                return new Outcome { RateLimited = true, RetryAfterMs = retryAfter };
            case >= 500:
                return new Outcome
                {
                    Transient = WorkloadIdentityException.ExchangeUnavailable("HTTP " + status),
                };
            default:
                throw WorkloadIdentityException.ExchangeUnavailable("HTTP " + status);
        }
    }

    /// <summary>One checked source token, or a <see cref="WorkloadIdentityException"/>.</summary>
    internal async Task<string> FetchSourceTokenAsync()
    {
        if (_source.IsBuiltIn)
        {
            return SourceHttp.CheckJws(
                _source.Describe(),
                await _source.FetchAsync(CancellationToken.None).ConfigureAwait(false)
            );
        }
        const string where = "callback source";
        // Disposed only once the callback has finished and any cancellation has been dispatched: after a timeout
        // the callback may still be running with the token.
        var cancel = new CancellationTokenSource();
        var cancelDispatched = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var fetch = Task.Run(() => _source.FetchAsync(cancel.Token));
        _ = Task.WhenAll(
                fetch.ContinueWith(
                    t => _ = t.Exception,
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default
                ),
                cancelDispatched.Task
            )
            .ContinueWith(
                _ => cancel.Dispose(),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
        var deadline = Task.Delay(CallbackTimeout);
        if (await Task.WhenAny(fetch, deadline).ConfigureAwait(false) != fetch)
        {
            // Cancel runs the callback's cancellation handlers synchronously; one that blocks or throws must not
            // hold up or break the shared refresh.
            _ = Task.Run(() =>
            {
                try
                {
                    cancel.Cancel();
                }
                catch (Exception)
                {
                    // A handler's own failure; the attempt already failed.
                }
                finally
                {
                    cancelDispatched.TrySetResult(true);
                }
            });
            throw WorkloadIdentityException.SourceUnavailable(
                where + " did not answer within " + FormatSeconds(CallbackTimeout) + " s"
            );
        }
        cancelDispatched.TrySetResult(true);
        string? token;
        try
        {
            token = await fetch.ConfigureAwait(false);
        }
        catch (WorkloadIdentityException)
        {
            throw;
        }
        catch (Exception)
        {
            throw WorkloadIdentityException.SourceUnavailable(where + " returned an error");
        }
        if (token == null)
        {
            throw WorkloadIdentityException.SourceUnavailable(where + " returned null");
        }
        return SourceHttp.CheckJws(where, token);
    }

    private static string FormatSeconds(TimeSpan duration)
    {
        var millis = (long)duration.TotalMilliseconds;
        return millis % 1000 == 0
            ? (millis / 1000).ToString(CultureInfo.InvariantCulture)
            : (millis / 1000.0).ToString(CultureInfo.InvariantCulture);
    }

    internal static long WithJitter(long millis)
    {
        _random ??= new Random(Guid.NewGuid().GetHashCode());
        return (long)(millis * (1 - Jitter + 2 * Jitter * _random.NextDouble()));
    }

    internal static double? RetryAfterMs(string? header)
    {
        if (
            header == null
            || !double.TryParse(
                header.Trim(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var seconds
            )
            || double.IsNaN(seconds)
        )
        {
            return null;
        }
        return Math.Min(Math.Max(seconds * 1000, 0), MaxRetryAfterMs);
    }

    internal static Result ParseSuccess(byte[] body)
    {
        var malformed = WorkloadIdentityException.ExchangeUnavailable("malformed 200 response");
        try
        {
            using var document = JsonDocument.Parse(body);
            var fields = document.RootElement;
            if (fields.ValueKind != JsonValueKind.Object)
            {
                throw malformed;
            }
            if (
                !NonEmptyString(fields, "access_token", out var token)
                || !fields.TryGetProperty("expires_in", out var expiresIn)
                || expiresIn.ValueKind != JsonValueKind.Number
                || !(expiresIn.GetDouble() > 0)
                || double.IsInfinity(expiresIn.GetDouble())
                || !NonEmptyString(fields, "issued_token_type", out _)
                || !NonEmptyString(fields, "token_type", out _)
            )
            {
                throw malformed;
            }
            // Optional in RFC 8693 when it matches the request, and only logged.
            var scope = "";
            if (fields.TryGetProperty("scope", out var scopeNode) && scopeNode.ValueKind != JsonValueKind.Null)
            {
                scope =
                    scopeNode.ValueKind == JsonValueKind.String
                        ? scopeNode.GetString()!
                        : scopeNode.GetRawText();
            }
            return new Result(token!, expiresIn.GetDouble(), scope);
        }
        catch (JsonException)
        {
            throw malformed;
        }
    }

    private static bool NonEmptyString(JsonElement fields, string key, out string? value)
    {
        value =
            fields.TryGetProperty(key, out var node) && node.ValueKind == JsonValueKind.String
                ? node.GetString()
                : null;
        return !string.IsNullOrEmpty(value);
    }

    internal static WorkloadIdentityException Rejected(byte[] body, string subjectToken)
    {
        string? error = null;
        string? description = null;
        try
        {
            // A non-JSON 400 is still a rejection.
            using var document = JsonDocument.Parse(body);
            // A server that echoes the submitted token must not turn it into an error field or a logged message.
            error = Redacted(document.RootElement, "error", subjectToken);
            description = Redacted(document.RootElement, "error_description", subjectToken);
        }
        catch (JsonException)
        {
            // no fields
        }
        var message = new StringBuilder("ElevenLabs WIF token exchange rejected (")
            .Append(error ?? "None")
            .Append("): ")
            .Append(description ?? "None");
        var claims = UnverifiedClaims(subjectToken);
        if (claims != null)
        {
            using (claims)
            {
                message
                    .Append(" Source token: iss=")
                    .Append(Claim(claims.RootElement, "iss"))
                    .Append(" aud=")
                    .Append(Claim(claims.RootElement, "aud"))
                    .Append(" sub=")
                    .Append(Claim(claims.RootElement, "sub"));
            }
        }
        return new WorkloadIdentityException(
            WorkloadIdentityErrorCategory.ExchangeRejected,
            message.ToString(),
            error,
            description
        );
    }

    private static string? Redacted(JsonElement fields, string key, string subjectToken) =>
        fields.ValueKind == JsonValueKind.Object
        && fields.TryGetProperty(key, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetString()!.Replace(subjectToken, "[redacted]")
            : null;

    private static string Claim(JsonElement claims, string key) =>
        !claims.TryGetProperty(key, out var value) ? "None"
        : value.ValueKind == JsonValueKind.String ? value.GetString()!
        : value.GetRawText();

    /// <summary>The source token's payload, decoded without verification, for error messages only.</summary>
    private static JsonDocument? UnverifiedClaims(string token)
    {
        var parts = token.Split('.');
        if (parts.Length < 2)
        {
            return null;
        }
        var payload = SourceHttp.Base64UrlDecode(parts[1]);
        if (payload == null)
        {
            return null;
        }
        try
        {
            var document = JsonDocument.Parse(payload);
            if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                return document;
            }
            document.Dispose();
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>
/// The exchange form, writable once: a caller's client that follows a 307/308 would resend the subject token to
/// the redirect target, and fails here instead, before any of the body goes out.
/// </summary>
internal sealed class OneShotContent : HttpContent
{
    private readonly byte[] _body;
    private int _sent;

    internal OneShotContent(IEnumerable<KeyValuePair<string, string>> form)
    {
        using var encoded = new FormUrlEncodedContent(form);
        _body = encoded.ReadAsByteArrayAsync().GetAwaiter().GetResult();
        Headers.ContentType = encoded.Headers.ContentType;
    }

    protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context)
    {
        if (Interlocked.Exchange(ref _sent, 1) != 0)
        {
            throw new ReplayedException();
        }
        return stream.WriteAsync(_body, 0, _body.Length);
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _body.Length;
        return true;
    }

    internal static bool WasReplayed(Exception? e)
    {
        for (; e != null; e = e.InnerException)
        {
            if (e is ReplayedException)
            {
                return true;
            }
        }
        return false;
    }

    private sealed class ReplayedException : InvalidOperationException
    {
        internal ReplayedException()
            : base("the exchange body was sent again") { }
    }
}
