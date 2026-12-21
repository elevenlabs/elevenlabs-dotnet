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
public record ReceptionConversationDetail : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("conversation_id")]
    public required string ConversationId { get; set; }

    [JsonPropertyName("workspace_id")]
    public required string WorkspaceId { get; set; }

    /// <value>The receptionist that took the conversation.</value>
    [JsonPropertyName("agent_id")]
    public required string AgentId { get; set; }

    [JsonPropertyName("channel")]
    public required UsageChannel Channel { get; set; }

    /// <value>Null off the phone.</value>
    [JsonPropertyName("direction")]
    public ReceptionConversationDetailDirection? Direction { get; set; }

    /// <value>The telephony provider's id for the inbound leg, e.g. the Twilio CallSid; null off the phone.</value>
    [JsonPropertyName("call_sid")]
    public string? CallSid { get; set; }

    [JsonPropertyName("status")]
    public required ReceptionConversationDetailStatus Status { get; set; }

    [JsonPropertyName("start_time_unix_secs")]
    public required int StartTimeUnixSecs { get; set; }

    [JsonPropertyName("call_duration_secs")]
    public required int CallDurationSecs { get; set; }

    /// <value>The conversation's usage, in the same shape as the usage API.</value>
    [JsonPropertyName("usage")]
    public required ReceptionConversationUsage Usage { get; set; }

    [JsonPropertyName("analysis")]
    public required ReceptionConversationAnalysis Analysis { get; set; }

    [JsonPropertyName("recording_available")]
    public required bool RecordingAvailable { get; set; }

    [JsonPropertyName("transcript")]
    public IEnumerable<ReceptionTranscriptTurn> Transcript { get; set; } =
        new List<ReceptionTranscriptTurn>();

    /// <value>Messages the caller left on the conversation.</value>
    [JsonPropertyName("messages")]
    public IEnumerable<ReceptionConversationCallerMessage> Messages { get; set; } =
        new List<ReceptionConversationCallerMessage>();

    /// <value>Questions the receptionist could not answer on the conversation.</value>
    [JsonPropertyName("knowledge_gaps")]
    public IEnumerable<ReceptionConversationKnowledgeGap> KnowledgeGaps { get; set; } =
        new List<ReceptionConversationKnowledgeGap>();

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
    public virtual bool Equals(ReceptionConversationDetail? other)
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
            && ValueEquality.AreEqual(ConversationId, other.ConversationId)
            && ValueEquality.AreEqual(WorkspaceId, other.WorkspaceId)
            && ValueEquality.AreEqual(AgentId, other.AgentId)
            && ValueEquality.AreEqual(Channel, other.Channel)
            && ValueEquality.AreEqual(Direction, other.Direction)
            && ValueEquality.AreEqual(CallSid, other.CallSid)
            && ValueEquality.AreEqual(Status, other.Status)
            && ValueEquality.AreEqual(StartTimeUnixSecs, other.StartTimeUnixSecs)
            && ValueEquality.AreEqual(CallDurationSecs, other.CallDurationSecs)
            && ValueEquality.AreEqual(Usage, other.Usage)
            && ValueEquality.AreEqual(Analysis, other.Analysis)
            && ValueEquality.AreEqual(RecordingAvailable, other.RecordingAvailable)
            && ValueEquality.AreEqual(Transcript, other.Transcript)
            && ValueEquality.AreEqual(Messages, other.Messages)
            && ValueEquality.AreEqual(KnowledgeGaps, other.KnowledgeGaps)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ConversationId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(WorkspaceId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AgentId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Channel);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Direction);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallSid);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Status);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(StartTimeUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallDurationSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Usage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Analysis);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RecordingAvailable);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Transcript);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Messages);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(KnowledgeGaps);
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
