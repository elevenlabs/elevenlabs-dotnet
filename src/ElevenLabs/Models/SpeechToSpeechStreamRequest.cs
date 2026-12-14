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
public record SpeechToSpeechStreamRequest : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>The audio file which holds the content and emotion that will control the generated speech.</value>
    [JsonPropertyName("audio")]
    public required FileParameter Audio { get; set; }

    /// <value>Identifier of the model that will be used, you can query them using GET /v1/models. The model needs to have support for speech to speech, you can check this using the can_do_voice_conversion property.</value>
    [JsonPropertyName("model_id")]
    public string? ModelId { get; set; }

    /// <value>Voice settings overriding stored settings for the given voice. They are applied only on the given request. Needs to be send as a JSON encoded string.</value>
    [JsonPropertyName("voice_settings")]
    public string? VoiceSettings { get; set; }

    /// <value>If specified, our system will make a best effort to sample deterministically, such that repeated requests with the same seed and parameters should return the same result. Determinism is not guaranteed. Must be integer between 0 and 4294967295.</value>
    [JsonPropertyName("seed")]
    public int? Seed { get; set; }

    /// <value>If set, will remove the background noise from your audio input using our audio isolation model. Only applies to Voice Changer.</value>
    [JsonPropertyName("remove_background_noise")]
    public bool? RemoveBackgroundNoise { get; set; }

    /// <value>The format of input audio. Options are 'pcm_s16le_16' or 'other' For `pcm_s16le_16`, the input audio must be 16-bit PCM at a 16kHz sample rate, single channel (mono), and little-endian byte order. Latency will be lower than with passing an encoded waveform.</value>
    [JsonPropertyName("file_format")]
    public SpeechToSpeechStreamRequestFileFormat? FileFormat { get; set; }

    /// <value>Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.</value>
    [JsonPropertyName("voice_changer_mode")]
    public SpeechToSpeechStreamRequestVoiceChangerMode? VoiceChangerMode { get; set; }

    /// <value>Only usable with Voice Changer v2 models. Transposes the converted performance by this many semitones, on top of voice_changer_mode.</value>
    [JsonPropertyName("pitch_shift_semitones")]
    public double? PitchShiftSemitones { get; set; }

    /// <value>Only usable with Voice Changer v2 models. How far the output takes on an accent, from 0 (the speaker's accent, unchanged) to 1 (full): the target voice's own, or target_accent when set.</value>
    [JsonPropertyName("accent_strength")]
    public double? AccentStrength { get; set; }

    /// <value>Only usable with Voice Changer v2 models, in speech. Where the melody comes from, from 0 (the speaker's contour, in the voice's register) to 1 (a melody in the voice's own intonation). Unset uses the model's default, the speaker's contour.</value>
    [JsonPropertyName("melody_strength")]
    public double? MelodyStrength { get; set; }

    /// <value>Only usable with Voice Changer v2 models. How far the timing takes on the voice's own, from 0 (the speaker's timing) to 1 (the voice's speaking rate and pause length). Changes the output's duration. Speech only; singing keeps the song's timing.</value>
    [JsonPropertyName("cadence_strength")]
    public double? CadenceStrength { get; set; }

    /// <value>Only usable with Voice Changer v2 models. An accent to apply instead of the target voice's own, at accent_strength: one of american, british, australian, canadian, indian, nigerian, scottish, south_african.</value>
    [JsonPropertyName("target_accent")]
    public SpeechToSpeechStreamRequestTargetAccent? TargetAccent { get; set; }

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
    public virtual bool Equals(SpeechToSpeechStreamRequest? other)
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
            && ValueEquality.AreEqual(Audio, other.Audio)
            && ValueEquality.AreEqual(ModelId, other.ModelId)
            && ValueEquality.AreEqual(VoiceSettings, other.VoiceSettings)
            && ValueEquality.AreEqual(Seed, other.Seed)
            && ValueEquality.AreEqual(RemoveBackgroundNoise, other.RemoveBackgroundNoise)
            && ValueEquality.AreEqual(FileFormat, other.FileFormat)
            && ValueEquality.AreEqual(VoiceChangerMode, other.VoiceChangerMode)
            && ValueEquality.AreEqual(PitchShiftSemitones, other.PitchShiftSemitones)
            && ValueEquality.AreEqual(AccentStrength, other.AccentStrength)
            && ValueEquality.AreEqual(MelodyStrength, other.MelodyStrength)
            && ValueEquality.AreEqual(CadenceStrength, other.CadenceStrength)
            && ValueEquality.AreEqual(TargetAccent, other.TargetAccent)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Audio);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ModelId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(VoiceSettings);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Seed);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RemoveBackgroundNoise);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(FileFormat);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(VoiceChangerMode);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PitchShiftSemitones);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AccentStrength);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MelodyStrength);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CadenceStrength);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TargetAccent);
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
