using ElevenLabs.Core;

namespace ElevenLabs;

[Serializable]
public partial class ClientOptions
{
    /// <summary>
    /// The http headers sent with the request.
    /// </summary>
    internal Headers Headers { get; init; } = new();

    /// <summary>
    /// The Base URL for the API.
    /// </summary>
    public string BaseUrl { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    } = ElevenLabsClientEnvironment.Production;

    /// <summary>
    /// The http client used to make requests.
    /// </summary>
    public HttpClient HttpClient { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    } = global::ElevenLabs.Wif.DefaultHttpClients.Mark(DefaultHttpClientFactory.Create());

    /// <summary>
    /// Additional headers to be sent with HTTP requests.
    /// Headers with matching keys will be overwritten by headers set on the request.
    /// </summary>
    public IEnumerable<KeyValuePair<string, string?>> AdditionalHeaders
    {
        // Hand-written (see .fernignore): with WorkloadIdentity, LoggerFactory or a caller's HttpClient set, the
        // client constructor reads them through an internal marker header that it removes before sending anything.
        get =>
            WorkloadIdentity == null
            && LoggerFactory == null
            && global::ElevenLabs.Wif.DefaultHttpClients.IsDefault(HttpClient)
                ? _additionalHeaders
                : _additionalHeaders.Concat(
                    [global::ElevenLabs.Wif.ClientOptionsMarker.For(this, ref _markerId)]
                );
#if NET5_0_OR_GREATER
        init
#else
        set
#endif
        => _additionalHeaders = value ?? [];
    }

    private IEnumerable<KeyValuePair<string, string?>> _additionalHeaders = [];
    private string? _markerId;

    /// <summary>
    /// The max number of retries to attempt.
    /// </summary>
    public int MaxRetries { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    } = 2;

    /// <summary>
    /// The timeout for the request.
    /// </summary>
    public TimeSpan Timeout { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    } = TimeSpan.FromMilliseconds(240000);

    /// <summary>
    /// The xi-api-key header sent with every request.
    /// </summary>
    public string? ApiKey { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    } = null;

    /// <summary>
    /// Clones this and returns a new instance
    /// </summary>
    internal ClientOptions Clone()
    {
        return new ClientOptions
        {
            BaseUrl = BaseUrl,
            HttpClient = HttpClient,
            MaxRetries = MaxRetries,
            Timeout = Timeout,
            Headers = new Headers(new Dictionary<string, HeaderValue>(Headers)),
            AdditionalHeaders = _additionalHeaders,
            ApiKey = ApiKey,
            WorkloadIdentity = WorkloadIdentity,
            LoggerFactory = LoggerFactory,
        };
    }
}
