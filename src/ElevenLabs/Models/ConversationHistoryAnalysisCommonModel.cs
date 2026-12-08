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
public record ConversationHistoryAnalysisCommonModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("evaluation_criteria_results")]
    public Dictionary<
        string,
        ConversationHistoryEvaluationCriteriaResultCommonModel
    >? EvaluationCriteriaResults { get; set; }

    [JsonPropertyName("data_collection_results")]
    public Dictionary<string, DataCollectionResultCommonModel>? DataCollectionResults { get; set; }

    [JsonPropertyName("evaluation_criteria_results_list")]
    public IEnumerable<ConversationHistoryEvaluationCriteriaResultCommonModel>? EvaluationCriteriaResultsList { get; set; }

    [JsonPropertyName("data_collection_results_list")]
    public IEnumerable<DataCollectionResultCommonModel>? DataCollectionResultsList { get; set; }

    [JsonPropertyName("call_successful")]
    public required EvaluationSuccessResult CallSuccessful { get; set; }

    [JsonPropertyName("call_success_score")]
    public double? CallSuccessScore { get; set; }

    [JsonPropertyName("transcript_summary")]
    public required string TranscriptSummary { get; set; }

    [JsonPropertyName("call_summary_title")]
    public string? CallSummaryTitle { get; set; }

    [JsonPropertyName("scoped")]
    public IEnumerable<ScopedAnalysisResult>? Scoped { get; set; }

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
    public virtual bool Equals(ConversationHistoryAnalysisCommonModel? other)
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
            && ValueEquality.AreEqual(EvaluationCriteriaResults, other.EvaluationCriteriaResults)
            && ValueEquality.AreEqual(DataCollectionResults, other.DataCollectionResults)
            && ValueEquality.AreEqual(
                EvaluationCriteriaResultsList,
                other.EvaluationCriteriaResultsList
            )
            && ValueEquality.AreEqual(DataCollectionResultsList, other.DataCollectionResultsList)
            && ValueEquality.AreEqual(CallSuccessful, other.CallSuccessful)
            && ValueEquality.AreEqual(CallSuccessScore, other.CallSuccessScore)
            && ValueEquality.AreEqual(TranscriptSummary, other.TranscriptSummary)
            && ValueEquality.AreEqual(CallSummaryTitle, other.CallSummaryTitle)
            && ValueEquality.AreEqual(Scoped, other.Scoped)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EvaluationCriteriaResults);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DataCollectionResults);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EvaluationCriteriaResultsList);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DataCollectionResultsList);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallSuccessful);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallSuccessScore);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TranscriptSummary);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallSummaryTitle);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Scoped);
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
