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
public record PrivacyConfigOutput : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>Whether to record the conversation</value>
    [JsonPropertyName("record_voice")]
    public bool? RecordVoice { get; set; }

    /// <value>The number of days to retain the conversation. -1 indicates there is no retention limit</value>
    [JsonPropertyName("retention_days")]
    public int? RetentionDays { get; set; }

    /// <value>Whether to delete the transcript and PII</value>
    [JsonPropertyName("delete_transcript_and_pii")]
    public bool? DeleteTranscriptAndPii { get; set; }

    /// <value>Whether to delete the audio</value>
    [JsonPropertyName("delete_audio")]
    public bool? DeleteAudio { get; set; }

    /// <value>Whether to apply the privacy settings to existing conversations</value>
    [JsonPropertyName("apply_to_existing_conversations")]
    public bool? ApplyToExistingConversations { get; set; }

    /// <value>Whether to enable zero retention mode - no PII data is stored</value>
    [JsonPropertyName("zero_retention_mode")]
    public bool? ZeroRetentionMode { get; set; }

    [JsonPropertyName("conversation_history_redaction")]
    public ConversationHistoryRedactionConfig? ConversationHistoryRedaction { get; set; }

    /// <value>Whether an agent remembers its end users, and how much of it it carries.</value>
    [JsonPropertyName("user_memory")]
    public UserMemorySettingsOutput? UserMemory { get; set; }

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
    public virtual bool Equals(PrivacyConfigOutput? other)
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
            && ValueEquality.AreEqual(RecordVoice, other.RecordVoice)
            && ValueEquality.AreEqual(RetentionDays, other.RetentionDays)
            && ValueEquality.AreEqual(DeleteTranscriptAndPii, other.DeleteTranscriptAndPii)
            && ValueEquality.AreEqual(DeleteAudio, other.DeleteAudio)
            && ValueEquality.AreEqual(
                ApplyToExistingConversations,
                other.ApplyToExistingConversations
            )
            && ValueEquality.AreEqual(ZeroRetentionMode, other.ZeroRetentionMode)
            && ValueEquality.AreEqual(
                ConversationHistoryRedaction,
                other.ConversationHistoryRedaction
            )
            && ValueEquality.AreEqual(UserMemory, other.UserMemory)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RecordVoice);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RetentionDays);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DeleteTranscriptAndPii);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DeleteAudio);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ApplyToExistingConversations);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ZeroRetentionMode);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ConversationHistoryRedaction);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(UserMemory);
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
