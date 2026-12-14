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
public record ConvAiWebhooks : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("post_call_webhook_id")]
    public string? PostCallWebhookId { get; set; }

    /// <value>List of event types to send via webhook. Options: transcript, audio, call_initiation_failure, answering_machine_detection, unredacted_transcript, unredacted_audio.</value>
    [JsonPropertyName("events")]
    public IEnumerable<WebhookEventType>? Events { get; set; }

    [JsonPropertyName("transcript_format")]
    public WebhookTranscriptFormat? TranscriptFormat { get; set; }

    /// <value>When the transcript format is OpenTelemetry, send the webhook envelope around the OTLP export. Set false to POST the export itself. Stored as true for every other transcript format.</value>
    [JsonPropertyName("include_envelope")]
    public bool? IncludeEnvelope { get; set; }

    /// <value>When true, JSON post-call transcription webhooks omit the turn-by-turn transcript. Analysis, metadata, and other conversation fields are still sent. Ignored for OpenTelemetry transcript format.</value>
    [JsonPropertyName("exclude_transcript")]
    public bool? ExcludeTranscript { get; set; }

    /// <value>
    /// When true, JSON post-call transcription and analysis webhooks send a smaller payload with the same structure. It leaves out:
    /// - null, `{}` and `[]` fields, and `false` booleans in transcript turns (a missing boolean means `false`);
    /// - fields that repeat another one, such as the `analysis` `*_list` copies (the keyed results and `scoped` stay), `detailed_model_usage`, `system__conversation_history`, the `system__time` variables, and a tool result's parsed `result`;
    /// - `metadata.features_usage` and each data collection item's `json_schema.description`.
    ///
    /// Combines with `exclude_transcript`. Ignored for the OpenTelemetry format.
    /// </value>
    [JsonPropertyName("lite_payload")]
    public bool? LitePayload { get; set; }

    /// <value>When true, post-call audio webhooks carry a download link to the stored recording (`audio_url`, valid for 24 hours) instead of the base64 MP3 (`full_audio`). Cannot be enabled in zero retention mode or with conversation encryption. The MP3 is still sent when the recording is not stored, and for unredacted audio.</value>
    [JsonPropertyName("audio_as_url")]
    public bool? AudioAsUrl { get; set; }

    /// <value>DEPRECATED: Use 'events' field instead. Whether to send audio data with post-call webhooks for ConvAI conversations</value>
    [JsonPropertyName("send_audio")]
    public bool? SendAudio { get; set; }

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
    public virtual bool Equals(ConvAiWebhooks? other)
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
            && ValueEquality.AreEqual(PostCallWebhookId, other.PostCallWebhookId)
            && ValueEquality.AreEqual(Events, other.Events)
            && ValueEquality.AreEqual(TranscriptFormat, other.TranscriptFormat)
            && ValueEquality.AreEqual(IncludeEnvelope, other.IncludeEnvelope)
            && ValueEquality.AreEqual(ExcludeTranscript, other.ExcludeTranscript)
            && ValueEquality.AreEqual(LitePayload, other.LitePayload)
            && ValueEquality.AreEqual(AudioAsUrl, other.AudioAsUrl)
            && ValueEquality.AreEqual(SendAudio, other.SendAudio)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PostCallWebhookId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Events);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TranscriptFormat);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(IncludeEnvelope);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ExcludeTranscript);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LitePayload);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AudioAsUrl);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(SendAudio);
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
