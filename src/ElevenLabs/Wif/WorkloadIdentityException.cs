namespace ElevenLabs.Wif;

/// <summary>Categories from the WIF client behavior spec; identical in every SDK.</summary>
public enum WorkloadIdentityErrorCategory
{
    ConfigInvalid,
    SourceTokenUnavailable,
    ExchangeRejected,
    ExchangeUnavailable,
    TokenRejected,
}

/// <summary>
/// A workload identity federation failure; branch on <see cref="Category"/>, never on the message.
/// Configuration errors are thrown when the client is constructed; others when a request or a WebSocket
/// connect needs a token. <see cref="Find"/> gets one out of a wrapping exception.
/// </summary>
public class WorkloadIdentityException : ElevenLabsClientException
{
    private readonly bool _permanent;

    internal WorkloadIdentityException(
        WorkloadIdentityErrorCategory category,
        string message,
        string? oauthError = null,
        string? oauthErrorDescription = null,
        bool permanent = false
    )
        : base(message)
    {
        Category = category;
        OAuthError = oauthError;
        OAuthErrorDescription = oauthErrorDescription;
        _permanent = permanent;
    }

    public WorkloadIdentityErrorCategory Category { get; }

    /// <summary>The spec's name for the category, such as <c>config_invalid</c>.</summary>
    public string CategoryName => NameOf(Category);

    /// <summary>The exchange's OAuth <c>error</c>, on <see cref="WorkloadIdentityErrorCategory.ExchangeRejected"/> only.</summary>
    public string? OAuthError { get; }

    /// <summary>The exchange's OAuth <c>error_description</c>, on <see cref="WorkloadIdentityErrorCategory.ExchangeRejected"/> only.</summary>
    public string? OAuthErrorDescription { get; }

    /// <summary>Whether retrying the attempt that threw it is pointless.</summary>
    internal bool IsPermanent => Category == WorkloadIdentityErrorCategory.ConfigInvalid || _permanent;

    /// <summary>The WIF failure in <paramref name="exception"/> or its inner exceptions, if there is one.</summary>
    public static WorkloadIdentityException? Find(Exception? exception)
    {
        for (var e = exception; e != null; e = e.InnerException)
        {
            if (e is WorkloadIdentityException wif)
            {
                return wif;
            }
            if (e is AggregateException aggregate)
            {
                foreach (var inner in aggregate.InnerExceptions)
                {
                    var found = Find(inner);
                    if (found != null)
                    {
                        return found;
                    }
                }
                // InnerException is InnerExceptions[0], already searched: going on would search it twice.
                return null;
            }
        }
        return null;
    }

    internal static string NameOf(WorkloadIdentityErrorCategory category) =>
        category switch
        {
            WorkloadIdentityErrorCategory.ConfigInvalid => "config_invalid",
            WorkloadIdentityErrorCategory.SourceTokenUnavailable => "source_token_unavailable",
            WorkloadIdentityErrorCategory.ExchangeRejected => "exchange_rejected",
            WorkloadIdentityErrorCategory.ExchangeUnavailable => "exchange_unavailable",
            _ => "token_rejected",
        };

    private static WorkloadIdentityException Of(
        WorkloadIdentityErrorCategory category,
        string cause,
        bool permanent
    ) => new(category, "ElevenLabs WIF " + NameOf(category) + ": " + cause, permanent: permanent);

    internal static WorkloadIdentityException ConfigInvalid(string cause) =>
        Of(WorkloadIdentityErrorCategory.ConfigInvalid, cause, true);

    internal static WorkloadIdentityException SourceUnavailable(string cause) =>
        Of(WorkloadIdentityErrorCategory.SourceTokenUnavailable, cause, false);

    /// <summary>A source_token_unavailable that no retry can fix, such as an unset variable or a refused URL.</summary>
    internal static WorkloadIdentityException SourceMisconfigured(string cause) =>
        Of(WorkloadIdentityErrorCategory.SourceTokenUnavailable, cause, true);

    internal static WorkloadIdentityException ExchangeUnavailable(string cause) =>
        Of(WorkloadIdentityErrorCategory.ExchangeUnavailable, cause, false);

    internal static WorkloadIdentityException TokenRejected(string cause) =>
        Of(WorkloadIdentityErrorCategory.TokenRejected, cause, false);
}
