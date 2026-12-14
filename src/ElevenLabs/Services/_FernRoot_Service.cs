using System.Net.Http.Json;
using ElevenLabs.Config;
using ElevenLabs.Http;
using ElevenLabs.Http.Exceptions;
using ElevenLabs.Http.Extensions;
using ElevenLabs.Http.Handlers;
using ElevenLabs.Http.Serialization;

namespace ElevenLabs.Services;

/// <summary>
/// Service class providing access to API endpoints for _FernRoot_Service.
/// Inherits HTTP client management, JSON serialization, and streaming capabilities from the base service.
/// Each method corresponds to an API operation and handles request building, execution, and response parsing.
/// </summary>
internal class _FernRoot_Service : BaseService
{
    private RequestConfig? _deleteV1SupportTicketsTicketIdAsyncConfig;

    internal _FernRoot_Service(global::ElevenLabs.Http.Client httpClient)
        : base(httpClient) { }

    /// <summary>
    /// Sets method-level configuration for <c>DeleteV1SupportTicketsTicketIdAsync</c>.
    /// Method-level config overrides service-level config but is overridden by per-request config.
    /// </summary>
    public _FernRoot_Service SetDeleteV1SupportTicketsTicketIdAsyncConfig(RequestConfig config)
    {
        _deleteV1SupportTicketsTicketIdAsyncConfig = config;
        return this;
    }

    public async global::System.Threading.Tasks.Task DeleteV1SupportTicketsTicketIdAsync(
        string ticketId,
        RequestConfig? requestConfig = null,
        CancellationToken cancellationToken = default
    )
    {
        if (ticketId is null)
            throw new ArgumentNullException(nameof(ticketId));

        var resolvedConfig = GetResolvedConfig(
            _deleteV1SupportTicketsTicketIdAsyncConfig,
            requestConfig
        );

        var request = new RequestBuilder(HttpMethod.Delete, "v1/support/tickets/{ticket_id}")
            .SetPathParameter("ticket_id", ticketId)
            .Build();

        var response = await ExecuteAsync(request, resolvedConfig, cancellationToken)
            .ConfigureAwait(false);
    }
}
