using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ElevenLabs.Wif;

/// <summary>
/// One client's workload identity federation: the credentials, the token cache per base URL it was bound to,
/// the request handler and the WebSocket handshake credentials. The HTTP <c>Client</c> creates it.
/// </summary>
internal sealed class WorkloadIdentityAuth
{
    internal const string ApiKeyEnv = "ELEVENLABS_API_KEY";
    internal const string ApiKeyHeader = "xi-api-key";

    /// <summary>A base URL whose origin gets the token, and that base URL's own token cache.</summary>
    internal sealed class Binding(Uri baseUrl, TokenManager manager)
    {
        internal Uri BaseUrl { get; } = baseUrl;
        internal TokenManager Manager { get; } = manager;
    }

    private readonly WorkloadIdentityCredentials _credentials;
    private readonly HttpMessageInvoker _transport;
    private readonly ILogger _logger;
    private readonly object _gate = new();

    /// <summary>
    /// Every base URL the client was bound to, the current one first. Earlier ones keep their tokens: a
    /// WebSocket client created before a base URL change still connects to the old one.
    /// </summary>
    private volatile Binding[] _bindings = [];

    private WorkloadIdentityAuth(
        WorkloadIdentityCredentials credentials,
        HttpMessageInvoker transport,
        ILogger logger
    )
    {
        _credentials = credentials;
        _transport = transport;
        _logger = logger;
    }

    internal static ILogger LoggerFrom(ILoggerFactory? factory) =>
        factory?.CreateLogger("ElevenLabs.Wif") ?? NullLogger.Instance;

    /// <summary>
    /// Applies the credential precedence: an API key or WIF credentials passed to the client, then
    /// ELEVENLABS_API_KEY, then the config file ELEVENLABS_WIF_CONFIG names. Returns null for API key mode.
    /// <paramref name="apiKey"/> is the key the client resolved, which may come from ELEVENLABS_API_KEY;
    /// <paramref name="optionsApiKey"/> is ClientOptions.ApiKey, which is always passed explicitly.
    /// </summary>
    internal static WorkloadIdentityAuth? Resolve(
        string? apiKey,
        WorkloadIdentityCredentials? credentials,
        HttpMessageInvoker transport,
        ILogger logger,
        string? optionsApiKey = null
    )
    {
        var envKey = Env.Get(ApiKeyEnv);
        // The generated constructor folds ELEVENLABS_API_KEY into apiKey, so a constructor argument equal to it
        // can't be told apart; ClientOptions.ApiKey can.
        var apiKeyPassed =
            !string.IsNullOrEmpty(optionsApiKey) || (!string.IsNullOrEmpty(apiKey) && apiKey != envKey);
        if (credentials != null)
        {
            if (apiKeyPassed)
            {
                throw WorkloadIdentityException.ConfigInvalid(
                    "pass either an API key or workload identity credentials, not both"
                );
            }
        }
        else if (apiKeyPassed)
        {
            logger.LogDebug("ElevenLabs credentials: argument");
            return null;
        }
        else if (envKey != null)
        {
            logger.LogDebug("ElevenLabs credentials: env {Env}", ApiKeyEnv);
            if (Env.Get(WorkloadIdentityCredentials.ConfigEnv) != null)
            {
                logger.LogWarning(
                    "{ApiKeyEnv} is set, so {ConfigEnv} is ignored",
                    ApiKeyEnv,
                    WorkloadIdentityCredentials.ConfigEnv
                );
            }
            return null;
        }
        else
        {
            credentials = WorkloadIdentityCredentials.FromEnvironment();
            if (credentials == null)
            {
                return null;
            }
        }
        logger.LogDebug(
            "ElevenLabs credentials: {Origin} (pool {Pool})",
            credentials.Origin,
            credentials.Pool
        );
        return new WorkloadIdentityAuth(credentials, transport, logger);
    }

    /// <summary>
    /// Makes <paramref name="baseUrl"/> the current base URL: its exchange goes to that host, with its own
    /// token cache, so a token from one host never goes to another. Throws config_invalid, changing nothing,
    /// unless it is https (plain http only on loopback).
    /// </summary>
    internal void Bind(Uri baseUrl)
    {
        if (!Urls.IsHttpsOrLoopback(baseUrl) || !(baseUrl.Scheme == "http" || baseUrl.Scheme == "https"))
        {
            throw WorkloadIdentityException.ConfigInvalid(
                "the client base URL must be https (plain http only on loopback)"
            );
        }
        lock (_gate)
        {
            var known = _bindings.FirstOrDefault(b => b.BaseUrl == baseUrl);
            var binding =
                known
                ?? new Binding(
                    baseUrl,
                    new TokenManager(new Exchanger(baseUrl, _credentials, _transport), _logger)
                );
            _bindings = [binding, .. _bindings.Where(b => b != binding)];
        }
    }

    /// <summary>The current base URL's token cache; tests only.</summary>
    internal TokenManager? Manager => _bindings.FirstOrDefault()?.Manager;

    /// <summary>The token cache for requests to <paramref name="url"/>'s origin; the current base URL wins when several match.</summary>
    internal TokenManager? ManagerFor(Uri url) =>
        url.IsAbsoluteUri
            ? _bindings.FirstOrDefault(b => Urls.SameOrigin(url, b.BaseUrl))?.Manager
            : null;

    /// <summary>
    /// In API key mode, sends ELEVENLABS_API_KEY as read by <see cref="Resolve"/> when no key was passed: the
    /// key that is sent and the precedence that chose it come from the same lookup.
    /// </summary>
    internal static KeyValuePair<string, string?>[] WithEnvironmentApiKey(
        KeyValuePair<string, string?>[] headers
    )
    {
        var envKey = Env.Get(ApiKeyEnv);
        if (
            envKey == null
            || headers.Any(h =>
                !string.IsNullOrEmpty(h.Value)
                && string.Equals(h.Key, ApiKeyHeader, StringComparison.OrdinalIgnoreCase)
            )
        )
        {
            return headers;
        }
        return
        [
            .. headers.Where(h => !string.Equals(h.Key, ApiKeyHeader, StringComparison.OrdinalIgnoreCase)),
            new(ApiKeyHeader, envKey),
        ];
    }

    /// <summary>Removes xi-api-key from the client's default headers: WIF never sends one.</summary>
    internal static KeyValuePair<string, string?>[] WithoutApiKey(
        IEnumerable<KeyValuePair<string, string?>> headers
    ) =>
        headers
            .Where(h => !string.Equals(h.Key, ApiKeyHeader, StringComparison.OrdinalIgnoreCase))
            .ToArray();

    /// <summary>
    /// The WebSocket handshake credentials: the token for the handshake's origin, from the same cache as HTTP.
    /// An Authorization header the caller set on the socket wins, and then nothing is exchanged.
    /// </summary>
    internal async Task<IReadOnlyDictionary<string, string>> HandshakeCredentialsAsync(
        bool authorizationSupplied,
        bool authorizationDefaulted,
        CancellationToken cancellationToken
    )
    {
        var none = new Dictionary<string, string>();
        var handshake = WifHandshake.Current;
        if (authorizationSupplied || handshake == null)
        {
            return none;
        }
        var manager = ManagerFor(handshake.Uri);
        if (manager == null)
        {
            return none;
        }
        if (!Urls.IsHttpsOrLoopback(handshake.Uri))
        {
            throw WorkloadIdentityException.ConfigInvalid(
                "the request URL must be https (plain http only on loopback)"
            );
        }
        var token = await manager.GetAsync(cancellationToken).ConfigureAwait(false);
        handshake.Track(manager, token);
        return new Dictionary<string, string> { ["Authorization"] = "Bearer " + token };
    }
}

/// <summary>
/// Sends the WIF token, never xi-api-key, and retries once with a fresh token on a 401 invalid_wif_token. It
/// sits above the SDK's retries and the caller's HttpClient, whose redirect handling drops Authorization on
/// every redirect.
/// </summary>
internal sealed class WorkloadIdentityHandler(WorkloadIdentityAuth auth, HttpMessageHandler inner, bool disposeInner)
    : DelegatingHandler(inner)
{
    private const string InvalidWifToken = "invalid_wif_token";
    private const int MaxUnauthorizedPeek = 64 * 1024;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        // Only the API's own origins get the token: requests may go elsewhere through per-call base URLs.
        // One cache per request, even if the base URL changes meanwhile.
        var manager = request.RequestUri == null ? null : auth.ManagerFor(request.RequestUri);
        if (manager == null)
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        // Checked on every request, not only the base URL: the token must never go out in cleartext.
        if (!Urls.IsHttpsOrLoopback(request.RequestUri))
        {
            throw WorkloadIdentityException.ConfigInvalid(
                "the request URL must be https (plain http only on loopback)"
            );
        }
        var token = await manager.GetAsync(cancellationToken).ConfigureAwait(false);
        var response = await SendWithTokenAsync(request, token, cancellationToken).ConfigureAwait(false);
        if (!await IsInvalidWifTokenAsync(response).ConfigureAwait(false))
        {
            return response;
        }
        response.Dispose();
        manager.Invalidate(token);

        // Retryable content is copied for every send below, so the original can be sent again; a stream
        // was consumed by the first send.
        if (!Core.RetryableRequestContent.IsRetryable(request))
        {
            throw WorkloadIdentityException.TokenRejected(
                "the token expired and the request body cannot be replayed"
            );
        }
        token = await manager.GetAsync(cancellationToken).ConfigureAwait(false);
        response = await SendWithTokenAsync(request, token, cancellationToken).ConfigureAwait(false);
        if (await IsInvalidWifTokenAsync(response).ConfigureAwait(false))
        {
            response.Dispose();
            manager.Invalidate(token); // so the next request exchanges again instead of sending it
            throw WorkloadIdentityException.TokenRejected("the API rejected a fresh token");
        }
        return response;
    }

    private Task<HttpResponseMessage> SendWithTokenAsync(
        HttpRequestMessage request,
        string token,
        CancellationToken cancellationToken
    )
    {
        request.Headers.Remove(WorkloadIdentityAuth.ApiKeyHeader);
        request.Headers.Remove("Authorization");
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
        return base.SendAsync(request, cancellationToken);
    }

    /// <summary>Reads a 401's body only, which stays readable: a 401 is buffered on its way up anyway.</summary>
    private static async Task<bool> IsInvalidWifTokenAsync(HttpResponseMessage response)
    {
        if ((int)response.StatusCode != 401)
        {
            return false;
        }
        try
        {
            await response.Content.LoadIntoBufferAsync().ConfigureAwait(false);
            var body = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            if (body.Length > MaxUnauthorizedPeek)
            {
                return false;
            }
            using var document = JsonDocument.Parse(body);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("detail", out var detail)
                && detail.ValueKind == JsonValueKind.Object
                && detail.TryGetProperty("status", out var status)
                && status.ValueKind == JsonValueKind.String
                && status.GetString() == InvalidWifToken;
        }
        catch (Exception)
        {
            return false;
        }
    }

    protected override void Dispose(bool disposing)
    {
        // DelegatingHandler's own Dispose only disposes the inner handler, which may belong to the caller.
        if (disposeInner)
        {
            base.Dispose(disposing);
        }
    }
}

/// <summary>
/// One WebSocket handshake: its URL, set by the connection before it resolves the handshake headers, and the
/// token those headers carried. The realtime servers accept the handshake, send auth_error and close instead
/// of answering 401, so an auth_error drops that token and the next connect, including a reconnect,
/// exchanges a fresh one.
/// </summary>
internal sealed class WifHandshake
{
    private const int MaxWatchedMessage = 4 * 1024;
    private static readonly AsyncLocal<WifHandshake?> Ambient = new();

    private TokenManager? _manager;
    private string? _token;
    private int _done;

    private WifHandshake(Uri uri) => Uri = uri;

    internal Uri Uri { get; }

    /// <summary>The handshake being prepared on this async flow, if any.</summary>
    internal static WifHandshake? Current => Ambient.Value;

    /// <summary>Starts a handshake to <paramref name="uri"/> for the headers resolved on this async flow.</summary>
    internal static WifHandshake Begin(Uri uri)
    {
        var handshake = new WifHandshake(uri);
        Ambient.Value = handshake;
        return handshake;
    }

    internal void Track(TokenManager manager, string token)
    {
        _manager = manager;
        _token = token;
    }

    /// <summary>Checks one text message; <paramref name="message"/> is left at position 0.</summary>
    internal void Watch(Stream message)
    {
        if (_token == null || Volatile.Read(ref _done) != 0 || message.Length > MaxWatchedMessage)
        {
            return;
        }
        var bytes = new byte[message.Length];
        message.Position = 0;
        var read = 0;
        int n;
        while (read < bytes.Length && (n = message.Read(bytes, read, bytes.Length - read)) > 0)
        {
            read += n;
        }
        message.Position = 0;
        if (IsAuthError(Encoding.UTF8.GetString(bytes, 0, read)) && Interlocked.Exchange(ref _done, 1) == 0)
        {
            _manager!.Invalidate(_token);
        }
    }

    internal static bool IsAuthError(string text)
    {
        if (text.Length > MaxWatchedMessage || text.IndexOf("auth_error", StringComparison.Ordinal) < 0)
        {
            return false;
        }
        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("message_type", out var type)
                && type.ValueKind == JsonValueKind.String
                && type.GetString() == "auth_error";
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

/// <summary>
/// Carries <see cref="ClientOptions.WorkloadIdentity"/> and <see cref="ClientOptions.LoggerFactory"/> to the
/// HTTP <c>Client</c>, which sees only the default headers: the options add an internal marker header naming
/// them, and the client removes it before anything is sent.
/// </summary>
internal static class ClientOptionsMarker
{
    internal const string Header = "X-ElevenLabs-Internal-Options-Ref";

    private static readonly ConcurrentDictionary<string, WeakReference<ClientOptions>> Registry = new();

    internal static KeyValuePair<string, string?> For(ClientOptions options, ref string? id)
    {
        var current = Volatile.Read(ref id);
        if (current == null)
        {
            foreach (var dead in Registry.Where(e => !e.Value.TryGetTarget(out _)).ToList())
            {
                Registry.TryRemove(dead.Key, out _);
            }
            // Registered before it is published, so no reader ever sees an id the registry lacks.
            var fresh = Guid.NewGuid().ToString("N");
            Registry[fresh] = new WeakReference<ClientOptions>(options);
            current = Interlocked.CompareExchange(ref id, fresh, null);
            if (current == null)
            {
                current = fresh;
            }
            else
            {
                Registry.TryRemove(fresh, out _); // another thread published first
            }
        }
        return new KeyValuePair<string, string?>(Header, current);
    }

    /// <summary>The options a marker names, and the headers without any marker.</summary>
    internal static (ClientOptions? Options, KeyValuePair<string, string?>[] Headers) Take(
        IEnumerable<KeyValuePair<string, string?>> headers
    )
    {
        ClientOptions? options = null;
        var rest = new List<KeyValuePair<string, string?>>();
        foreach (var header in headers)
        {
            if (!string.Equals(header.Key, Header, StringComparison.OrdinalIgnoreCase))
            {
                rest.Add(header);
            }
            else if (
                header.Value != null
                && Registry.TryGetValue(header.Value, out var reference)
                && reference.TryGetTarget(out var target)
            )
            {
                options = target;
            }
        }
        return (options, rest.ToArray());
    }
}
