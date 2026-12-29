using ElevenLabs.Wif;
using Microsoft.Extensions.Logging;

namespace ElevenLabs;

public partial class ClientOptions
{
    /// <summary>
    /// Authenticates with workload identity federation instead of an API key: the client exchanges the
    /// workload's own ID token for short-lived access tokens. Setting it and an API key is an error. Without
    /// either, and without ELEVENLABS_API_KEY, the client reads the config file ELEVENLABS_WIF_CONFIG names.
    /// </summary>
    public WorkloadIdentityCredentials? WorkloadIdentity { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    }

    /// <summary>Receives the client's workload identity federation logs: credential choice, exchanges, warnings.</summary>
    public ILoggerFactory? LoggerFactory { get;
#if NET5_0_OR_GREATER
        init;
#else
        set;
#endif
    }
}
