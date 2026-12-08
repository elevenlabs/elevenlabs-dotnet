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
public record TransferToAgentToolResultSuccessModelOutput : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("result_type")]
    public TransferToAgentToolResultSuccessModelOutputResultType? ResultType { get; set; }

    [JsonPropertyName("status")]
    public TransferToAgentToolResultSuccessModelOutputStatus? Status { get; set; }

    [JsonPropertyName("from_agent")]
    public required string FromAgent { get; set; }

    [JsonPropertyName("to_agent")]
    public required string ToAgent { get; set; }

    [JsonPropertyName("to_node")]
    public string? ToNode { get; set; }

    [JsonPropertyName("condition")]
    public required string Condition { get; set; }

    [JsonPropertyName("delay_ms")]
    public int? DelayMs { get; set; }

    [JsonPropertyName("transfer_message")]
    public string? TransferMessage { get; set; }

    [JsonPropertyName("enable_transferred_agent_first_message")]
    public bool? EnableTransferredAgentFirstMessage { get; set; }

    [JsonPropertyName("branch_info")]
    public TransferToAgentToolResultSuccessModelOutputBranchInfo? BranchInfo { get; set; }

    [JsonPropertyName("preserve_client_tts_overrides")]
    public bool? PreserveClientTtsOverrides { get; set; }

    [JsonPropertyName("preserve_voice_settings")]
    public bool? PreserveVoiceSettings { get; set; }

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
    public virtual bool Equals(TransferToAgentToolResultSuccessModelOutput? other)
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
            && ValueEquality.AreEqual(ResultType, other.ResultType)
            && ValueEquality.AreEqual(Status, other.Status)
            && ValueEquality.AreEqual(FromAgent, other.FromAgent)
            && ValueEquality.AreEqual(ToAgent, other.ToAgent)
            && ValueEquality.AreEqual(ToNode, other.ToNode)
            && ValueEquality.AreEqual(Condition, other.Condition)
            && ValueEquality.AreEqual(DelayMs, other.DelayMs)
            && ValueEquality.AreEqual(TransferMessage, other.TransferMessage)
            && ValueEquality.AreEqual(
                EnableTransferredAgentFirstMessage,
                other.EnableTransferredAgentFirstMessage
            )
            && ValueEquality.AreEqual(BranchInfo, other.BranchInfo)
            && ValueEquality.AreEqual(PreserveClientTtsOverrides, other.PreserveClientTtsOverrides)
            && ValueEquality.AreEqual(PreserveVoiceSettings, other.PreserveVoiceSettings)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ResultType);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Status);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(FromAgent);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToAgent);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToNode);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Condition);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DelayMs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TransferMessage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EnableTransferredAgentFirstMessage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(BranchInfo);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PreserveClientTtsOverrides);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PreserveVoiceSettings);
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
