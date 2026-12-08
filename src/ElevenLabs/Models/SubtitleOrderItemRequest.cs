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
public record SubtitleOrderItemRequest : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>The type of order item.</value>
    [JsonPropertyName("kind")]
    public SubtitleOrderItemRequestKind? Kind { get; set; }

    /// <value>The IDs of the uploaded media files to generate subtitles for.</value>
    [JsonPropertyName("media_ids")]
    public IEnumerable<string> MediaIds { get; set; } = new List<string>();

    /// <value>The language code of the source media (e.g. 'en', 'es').</value>
    [JsonPropertyName("source_language")]
    public required string SourceLanguage { get; set; }

    /// <value>List of target language codes. Subtitles will be generated for each media file in each destination language.</value>
    [JsonPropertyName("destination_languages")]
    public IEnumerable<string> DestinationLanguages { get; set; } = new List<string>();

    [JsonPropertyName("cue_options")]
    public CueOptionsRequest? CueOptions { get; set; }

    /// <value>Whether subtitles should use SDH format, which includes descriptions for deaf and hard-of-hearing viewers.</value>
    [JsonPropertyName("sdh")]
    public bool? Sdh { get; set; }

    /// <value>Optional free-text instructions for the subtitling team.</value>
    [JsonPropertyName("instructions")]
    public string? Instructions { get; set; }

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
    public virtual bool Equals(SubtitleOrderItemRequest? other)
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
            && ValueEquality.AreEqual(Kind, other.Kind)
            && ValueEquality.AreEqual(MediaIds, other.MediaIds)
            && ValueEquality.AreEqual(SourceLanguage, other.SourceLanguage)
            && ValueEquality.AreEqual(DestinationLanguages, other.DestinationLanguages)
            && ValueEquality.AreEqual(CueOptions, other.CueOptions)
            && ValueEquality.AreEqual(Sdh, other.Sdh)
            && ValueEquality.AreEqual(Instructions, other.Instructions)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Kind);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MediaIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(SourceLanguage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DestinationLanguages);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CueOptions);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Sdh);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Instructions);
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
