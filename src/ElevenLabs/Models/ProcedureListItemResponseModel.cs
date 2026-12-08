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
public record ProcedureListItemResponseModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>Procedure ID</value>
    [JsonPropertyName("procedure_id")]
    public required string ProcedureId { get; set; }

    /// <value>Version ID of a version of the procedure. None for a procedure never versioned.</value>
    [JsonPropertyName("version_id")]
    public string? VersionId { get; set; }

    /// <value>Procedure name</value>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("type")]
    public required ProcedureType Type { get; set; }

    /// <value>When the agent should use this procedure. Empty string means this is a sub-procedure that should only start when another procedure references it.</value>
    [JsonPropertyName("trigger")]
    public string? Trigger { get; set; }

    /// <value>Tool IDs referenced in the procedure content</value>
    [JsonPropertyName("referenced_tool_ids")]
    public IEnumerable<string>? ReferencedToolIds { get; set; }

    /// <value>Knowledge base IDs referenced in the procedure content</value>
    [JsonPropertyName("referenced_kb_ids")]
    public IEnumerable<string>? ReferencedKbIds { get; set; }

    /// <value>Procedure IDs referenced in the procedure content</value>
    [JsonPropertyName("referenced_procedure_ids")]
    public IEnumerable<string>? ReferencedProcedureIds { get; set; }

    /// <value>Dynamic variable names used in the procedure content</value>
    [JsonPropertyName("referenced_dynamic_variables")]
    public IEnumerable<string>? ReferencedDynamicVariables { get; set; }

    /// <value>Dynamic variable names written by Update state steps</value>
    [JsonPropertyName("written_dynamic_variables")]
    public IEnumerable<string>? WrittenDynamicVariables { get; set; }

    /// <value>Procedure ID of the folder this procedure is placed in. None means root.</value>
    [JsonPropertyName("folder_parent_id")]
    public string? FolderParentId { get; set; }

    /// <value>The condition that controls if the procedure is visible to the agent in its procedure menu. None means always visible.</value>
    [JsonPropertyName("visibility")]
    public ProcedureVisibilityOutput? Visibility { get; set; }

    /// <value>True when the procedure has unpublished draft changes on this branch (a newly created or edited procedure not yet published). When true, the name, type, and trigger reflect that draft.</value>
    [JsonPropertyName("has_draft")]
    public required bool HasDraft { get; set; }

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
    public virtual bool Equals(ProcedureListItemResponseModel? other)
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
            && ValueEquality.AreEqual(ProcedureId, other.ProcedureId)
            && ValueEquality.AreEqual(VersionId, other.VersionId)
            && ValueEquality.AreEqual(Name, other.Name)
            && ValueEquality.AreEqual(Type, other.Type)
            && ValueEquality.AreEqual(Trigger, other.Trigger)
            && ValueEquality.AreEqual(ReferencedToolIds, other.ReferencedToolIds)
            && ValueEquality.AreEqual(ReferencedKbIds, other.ReferencedKbIds)
            && ValueEquality.AreEqual(ReferencedProcedureIds, other.ReferencedProcedureIds)
            && ValueEquality.AreEqual(ReferencedDynamicVariables, other.ReferencedDynamicVariables)
            && ValueEquality.AreEqual(WrittenDynamicVariables, other.WrittenDynamicVariables)
            && ValueEquality.AreEqual(FolderParentId, other.FolderParentId)
            && ValueEquality.AreEqual(Visibility, other.Visibility)
            && ValueEquality.AreEqual(HasDraft, other.HasDraft)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ProcedureId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(VersionId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Name);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Type);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Trigger);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ReferencedToolIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ReferencedKbIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ReferencedProcedureIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ReferencedDynamicVariables);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(WrittenDynamicVariables);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(FolderParentId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Visibility);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(HasDraft);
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
