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
using ElevenLabs.Reception.Workspaces;
using ElevenLabs.ServiceAccounts;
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
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[Serializable]
public record ConversationHistoryTranscriptApiIntegrationWebhookToolsResultCommonModelOutput
    : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("request_id")]
    public required string RequestId { get; set; }

    [JsonPropertyName("tool_name")]
    public required string ToolName { get; set; }

    /// <value>ID of the tool that produced this result: a workspace tool ID, 'mcp:&lt;server_id&gt;:&lt;tool_name&gt;' for MCP tools, or '__system_&lt;tool_name&gt;' for system tools. Not set for conversations recorded before tool IDs were tracked.</value>
    [JsonPropertyName("tool_id")]
    public string? ToolId { get; set; }

    [JsonPropertyName("result_value")]
    public required string ResultValue { get; set; }

    [JsonPropertyName("is_error")]
    public required bool IsError { get; set; }

    [JsonPropertyName("is_blocked")]
    public required bool IsBlocked { get; set; }

    [JsonPropertyName("tool_has_been_called")]
    public required bool ToolHasBeenCalled { get; set; }

    [JsonPropertyName("tool_latency_secs")]
    public required double ToolLatencySecs { get; set; }

    [JsonPropertyName("error_type")]
    public required string ErrorType { get; set; }

    [JsonPropertyName("raw_error_message")]
    public required string RawErrorMessage { get; set; }

    [JsonPropertyName("dynamic_variable_updates")]
    public IEnumerable<DynamicVariableUpdateCommonModel> DynamicVariableUpdates { get; set; } =
        new List<DynamicVariableUpdateCommonModel>();

    [JsonPropertyName("type")]
    public required ConversationHistoryTranscriptApiIntegrationWebhookToolsResultCommonModelOutputType Type { get; set; }

    [JsonPropertyName("integration_id")]
    public required string IntegrationId { get; set; }

    [JsonPropertyName("credential_id")]
    public required string CredentialId { get; set; }

    [JsonPropertyName("integration_connection_id")]
    public required string IntegrationConnectionId { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    /// <remarks>
    /// Written out rather than synthesized. A record's generated Equals compares every instance
    /// field, and `_extensionData` is a fresh Dictionary per instance compared by REFERENCE, so two
    /// identical models were never equal — silently defeating ==, Distinct(), HashSet membership,
    /// dictionary keys and test assertions for every model in the SDK. Excluding it loses nothing:
    /// it is a transient deserialization sink whose contents are copied into
    /// AdditionalProperties, which IS compared here.
    /// </remarks>
    public virtual bool Equals(
        ConversationHistoryTranscriptApiIntegrationWebhookToolsResultCommonModelOutput? other
    )
    {
        if (other is null)
        {
            return false;
        }
        if (ReferenceEquals(this, other))
        {
            return true;
        }
        // The synthesized record Equals compares EqualityContract, so a base instance never equals a
        // derived one. Hand-writing Equals drops that unless it is restated.
        if (EqualityContract != other.EqualityContract)
        {
            return false;
        }
        // Declared properties first: the additional-properties comparison walks a dictionary and
        // allocates a string per entry, and is the least likely of the three to differ, so letting
        // the cheap scalar comparisons short-circuit ahead of it matters for Distinct/HashSet over
        // large collections. Anchored on `true` so a model with no declared properties still emits
        // a valid expression.
        return true
            && ValueEquality.AreEqual(RequestId, other.RequestId)
            && ValueEquality.AreEqual(ToolName, other.ToolName)
            && ValueEquality.AreEqual(ToolId, other.ToolId)
            && ValueEquality.AreEqual(ResultValue, other.ResultValue)
            && ValueEquality.AreEqual(IsError, other.IsError)
            && ValueEquality.AreEqual(IsBlocked, other.IsBlocked)
            && ValueEquality.AreEqual(ToolHasBeenCalled, other.ToolHasBeenCalled)
            && ValueEquality.AreEqual(ToolLatencySecs, other.ToolLatencySecs)
            && ValueEquality.AreEqual(ErrorType, other.ErrorType)
            && ValueEquality.AreEqual(RawErrorMessage, other.RawErrorMessage)
            && ValueEquality.AreEqual(DynamicVariableUpdates, other.DynamicVariableUpdates)
            && ValueEquality.AreEqual(Type, other.Type)
            && ValueEquality.AreEqual(IntegrationId, other.IntegrationId)
            && ValueEquality.AreEqual(CredentialId, other.CredentialId)
            && ValueEquality.AreEqual(IntegrationConnectionId, other.IntegrationConnectionId)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RequestId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToolName);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToolId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ResultValue);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(IsError);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(IsBlocked);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToolHasBeenCalled);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToolLatencySecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ErrorType);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RawErrorMessage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DynamicVariableUpdates);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Type);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(IntegrationId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CredentialId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(IntegrationConnectionId);
            hash = (hash * 31) + AdditionalProperties.GetHashCode();
            return hash;
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
