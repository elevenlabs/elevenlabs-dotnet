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
public record VideoSegment : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("start_ms")]
    public required int StartMs { get; set; }

    [JsonPropertyName("end_ms")]
    public required int EndMs { get; set; }

    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("subjects")]
    public IEnumerable<string>? Subjects { get; set; }

    [JsonPropertyName("shot_type")]
    public string? ShotType { get; set; }

    [JsonPropertyName("camera_movement")]
    public string? CameraMovement { get; set; }

    [JsonPropertyName("transition_in")]
    public string? TransitionIn { get; set; }

    [JsonPropertyName("has_speech")]
    public bool? HasSpeech { get; set; }

    [JsonPropertyName("has_music")]
    public bool? HasMusic { get; set; }

    [JsonPropertyName("pacing")]
    public string? Pacing { get; set; }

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
    public virtual bool Equals(VideoSegment? other)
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
            && ValueEquality.AreEqual(StartMs, other.StartMs)
            && ValueEquality.AreEqual(EndMs, other.EndMs)
            && ValueEquality.AreEqual(Description, other.Description)
            && ValueEquality.AreEqual(Subjects, other.Subjects)
            && ValueEquality.AreEqual(ShotType, other.ShotType)
            && ValueEquality.AreEqual(CameraMovement, other.CameraMovement)
            && ValueEquality.AreEqual(TransitionIn, other.TransitionIn)
            && ValueEquality.AreEqual(HasSpeech, other.HasSpeech)
            && ValueEquality.AreEqual(HasMusic, other.HasMusic)
            && ValueEquality.AreEqual(Pacing, other.Pacing)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(StartMs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EndMs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Description);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Subjects);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ShotType);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CameraMovement);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TransitionIn);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(HasSpeech);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(HasMusic);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Pacing);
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
