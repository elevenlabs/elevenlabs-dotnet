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
public record GetPronunciationDictionaryWithRulesResponseModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>The ID of the pronunciation dictionary.</value>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <value>The ID of the latest version of the pronunciation dictionary.</value>
    [JsonPropertyName("latest_version_id")]
    public required string LatestVersionId { get; set; }

    /// <value>The number of rules in the latest version of the pronunciation dictionary.</value>
    [JsonPropertyName("latest_version_rules_num")]
    public required int LatestVersionRulesNum { get; set; }

    /// <value>The name of the pronunciation dictionary.</value>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <value>The permission on the resource of the pronunciation dictionary.</value>
    [JsonPropertyName("permission_on_resource")]
    public GetPronunciationDictionaryWithRulesResponseModelPermissionOnResource? PermissionOnResource { get; set; }

    /// <value>The user ID of the creator of the pronunciation dictionary.</value>
    [JsonPropertyName("created_by")]
    public required string CreatedBy { get; set; }

    /// <value>The creation time of the pronunciation dictionary in Unix timestamp.</value>
    [JsonPropertyName("creation_time_unix")]
    public required int CreationTimeUnix { get; set; }

    /// <value>The archive time of the pronunciation dictionary in Unix timestamp.</value>
    [JsonPropertyName("archived_time_unix")]
    public int? ArchivedTimeUnix { get; set; }

    /// <value>The description of the pronunciation dictionary.</value>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <value>The rules in the latest version of the pronunciation dictionary.</value>
    [JsonPropertyName("rules")]
    public IEnumerable<GetPronunciationDictionaryWithRulesResponseModelRulesItem> Rules { get; set; } =
        new List<GetPronunciationDictionaryWithRulesResponseModelRulesItem>();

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
    public virtual bool Equals(GetPronunciationDictionaryWithRulesResponseModel? other)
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
            && ValueEquality.AreEqual(Id, other.Id)
            && ValueEquality.AreEqual(LatestVersionId, other.LatestVersionId)
            && ValueEquality.AreEqual(LatestVersionRulesNum, other.LatestVersionRulesNum)
            && ValueEquality.AreEqual(Name, other.Name)
            && ValueEquality.AreEqual(PermissionOnResource, other.PermissionOnResource)
            && ValueEquality.AreEqual(CreatedBy, other.CreatedBy)
            && ValueEquality.AreEqual(CreationTimeUnix, other.CreationTimeUnix)
            && ValueEquality.AreEqual(ArchivedTimeUnix, other.ArchivedTimeUnix)
            && ValueEquality.AreEqual(Description, other.Description)
            && ValueEquality.AreEqual(Rules, other.Rules)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Id);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LatestVersionId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LatestVersionRulesNum);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Name);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PermissionOnResource);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CreatedBy);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CreationTimeUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ArchivedTimeUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Description);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Rules);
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
