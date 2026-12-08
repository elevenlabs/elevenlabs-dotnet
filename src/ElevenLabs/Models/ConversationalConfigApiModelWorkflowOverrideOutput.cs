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
public record ConversationalConfigApiModelWorkflowOverrideOutput : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>Configuration for conversational transcription</value>
    [JsonPropertyName("asr")]
    public AsrConversationalConfigWorkflowOverride? Asr { get; set; }

    /// <value>Configuration for turn detection</value>
    [JsonPropertyName("turn")]
    public TurnConfigWorkflowOverride? Turn { get; set; }

    /// <value>Configuration for conversational text to speech</value>
    [JsonPropertyName("tts")]
    public TtsConversationalConfigWorkflowOverrideOutput? Tts { get; set; }

    /// <value>Configuration for conversational events</value>
    [JsonPropertyName("conversation")]
    public ConversationConfigWorkflowOverrideOutput? Conversation { get; set; }

    /// <value>Language presets for conversations</value>
    [JsonPropertyName("language_presets")]
    public Dictionary<string, LanguagePresetOutput>? LanguagePresets { get; set; }

    /// <value>Configuration for voice activity detection</value>
    [JsonPropertyName("vad")]
    public VadConfigWorkflowOverride? Vad { get; set; }

    /// <value>Agent specific configuration</value>
    [JsonPropertyName("agent")]
    public AgentConfigApiModelWorkflowOverrideOutput? Agent { get; set; }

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
    public virtual bool Equals(ConversationalConfigApiModelWorkflowOverrideOutput? other)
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
            && ValueEquality.AreEqual(Asr, other.Asr)
            && ValueEquality.AreEqual(Turn, other.Turn)
            && ValueEquality.AreEqual(Tts, other.Tts)
            && ValueEquality.AreEqual(Conversation, other.Conversation)
            && ValueEquality.AreEqual(LanguagePresets, other.LanguagePresets)
            && ValueEquality.AreEqual(Vad, other.Vad)
            && ValueEquality.AreEqual(Agent, other.Agent)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Asr);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Turn);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Tts);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Conversation);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LanguagePresets);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Vad);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Agent);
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
