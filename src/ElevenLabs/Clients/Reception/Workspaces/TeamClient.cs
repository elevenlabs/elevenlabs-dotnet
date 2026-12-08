using ElevenLabs;
using ElevenLabs.Agents;
using ElevenLabs.Agents.Conversations;
using ElevenLabs.Agents.Dashboard;
using ElevenLabs.Agents.KnowledgeBase;
using ElevenLabs.Agents.McpServers;
using ElevenLabs.Agents.OutboundCampaigns;
using ElevenLabs.Agents.Procedures;
using ElevenLabs.Agents.Tests;
using ElevenLabs.Agents.Widget;
using ElevenLabs.Core;
using ElevenLabs.CustomerSupport;
using ElevenLabs.CustomerSupport.Requesters;
using ElevenLabs.Dubbing;
using ElevenLabs.Dubbing.Project;
using ElevenLabs.Dubbing.Project.Language;
using ElevenLabs.EnvironmentVariables;
using ElevenLabs.Flows;
using ElevenLabs.Flows.Templates;
using ElevenLabs.History;
using ElevenLabs.Music;
using ElevenLabs.Productions;
using ElevenLabs.Productions.Orders;
using ElevenLabs.PronunciationDictionaries;
using ElevenLabs.Reception;
using ElevenLabs.Reception.Products;
using ElevenLabs.Reception.Receptionists;
using ElevenLabs.Reception.Team;
using ElevenLabs.ServiceAccounts;
using ElevenLabs.Services;
using ElevenLabs.SpeechEngine;
using ElevenLabs.Studio;
using ElevenLabs.Studio.Projects;
using ElevenLabs.Studio.Projects.Chapters;
using ElevenLabs.Tokens;
using ElevenLabs.Voices;
using ElevenLabs.Voices.Pvc;
using ElevenLabs.Voices.Pvc.Verification;
using ElevenLabs.Workspace;
using ElevenLabs.Workspace.Analytics;
using ElevenLabs.Workspace.Groups;
using global::System.Linq;
using global::System.Threading;
using OneOf;

namespace ElevenLabs.Reception.Workspaces;

/// <summary>
/// Fern-shape client for TeamClient. Public surface mirrors Fern; execution delegates to the
/// internal legacy service runtime. Declared <c>partial</c> so the interface base
/// (<c>ITeamClient</c>, FSM-144) can be added in a sibling declaration.
/// </summary>
public partial class TeamClient
{
    private readonly TeamService _service;

    internal TeamClient(global::ElevenLabs.Http.Client httpClient)
    {
        _service = new TeamService(httpClient);
    }

    /// <summary>
    /// Sets service-level configuration for every method on this client.
    /// Overridden by method-level config and by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetConfig(config);
        return this;
    }

    /// <summary>
    /// Sets method-level configuration for <c>GetAsync</c>.
    /// Overrides service-level configuration; overridden by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetGetAsyncConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetGetAsyncConfig(config);
        return this;
    }

    /// <summary>
    /// Sets method-level configuration for <c>InviteAsync</c>.
    /// Overrides service-level configuration; overridden by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetInviteAsyncConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetInviteAsyncConfig(config);
        return this;
    }

    /// <summary>
    /// Sets method-level configuration for <c>ResendInviteAsync</c>.
    /// Overrides service-level configuration; overridden by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetResendInviteAsyncConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetResendInviteAsyncConfig(config);
        return this;
    }

    /// <summary>
    /// Sets method-level configuration for <c>RevokeInviteAsync</c>.
    /// Overrides service-level configuration; overridden by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetRevokeInviteAsyncConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetRevokeInviteAsyncConfig(config);
        return this;
    }

    /// <summary>
    /// Sets method-level configuration for <c>RemoveMemberAsync</c>.
    /// Overrides service-level configuration; overridden by per-call <c>RequestOptions</c>.
    /// </summary>
    public ITeamClient SetRemoveMemberAsyncConfig(global::ElevenLabs.Config.RequestConfig config)
    {
        _service.SetRemoveMemberAsyncConfig(config);
        return this;
    }

    /// <summary>The workspace's members, pending invites and team cap.</summary>
    public WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse> GetAsync(
        string workspaceId,
        GetTeamRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        new WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse>(
            WithRawResponseAdapter.Wrap(
                options,
                () =>
                    _service.GetAsync(
                        workspaceId,
                        request.XiApiKey,
                        cancellationToken: cancellationToken
                    )
            )
        );

    /// <summary>Email an invite to join the workspace, within the plan's team limit. Returns the updated team.</summary>
    public WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse> InviteAsync(
        string workspaceId,
        InviteTeamRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        new WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse>(
            WithRawResponseAdapter.Wrap(
                options,
                () =>
                    _service.InviteAsync(
                        request.Body,
                        workspaceId,
                        request.XiApiKey,
                        cancellationToken: cancellationToken
                    )
            )
        );

    /// <summary>Email a pending invite again. Returns the updated team.</summary>
    public WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse> ResendInviteAsync(
        string workspaceId,
        ResendInviteTeamRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        new WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse>(
            WithRawResponseAdapter.Wrap(
                options,
                () =>
                    _service.ResendInviteAsync(
                        request.Body,
                        workspaceId,
                        request.XiApiKey,
                        cancellationToken: cancellationToken
                    )
            )
        );

    /// <summary>Cancel a pending invite, freeing its seat. Returns the updated team.</summary>
    public WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse> RevokeInviteAsync(
        string workspaceId,
        RevokeInviteTeamRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        new WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse>(
            WithRawResponseAdapter.Wrap(
                options,
                () =>
                    _service.RevokeInviteAsync(
                        request.Body,
                        workspaceId,
                        request.XiApiKey,
                        cancellationToken: cancellationToken
                    )
            )
        );

    /// <summary>Remove a member from the workspace. Their seat goes to a suspended member, if any. Returns the updated team.</summary>
    public WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse> RemoveMemberAsync(
        string workspaceId,
        string userId,
        RemoveMemberTeamRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    ) =>
        new WithRawResponseTask<ReceptionResellerWorkspaceTeamResponse>(
            WithRawResponseAdapter.Wrap(
                options,
                () =>
                    _service.RemoveMemberAsync(
                        workspaceId,
                        userId,
                        request.XiApiKey,
                        cancellationToken: cancellationToken
                    )
            )
        );
}
