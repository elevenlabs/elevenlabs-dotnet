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
public record ConversationUserResponseModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("user_id")]
    public required string UserId { get; set; }

    [JsonPropertyName("last_contact_unix_secs")]
    public required int LastContactUnixSecs { get; set; }

    [JsonPropertyName("first_contact_unix_secs")]
    public required int FirstContactUnixSecs { get; set; }

    [JsonPropertyName("conversation_count")]
    public required int ConversationCount { get; set; }

    [JsonPropertyName("last_contact_agent_id")]
    public string? LastContactAgentId { get; set; }

    [JsonPropertyName("last_contact_conversation_id")]
    public required string LastContactConversationId { get; set; }

    [JsonPropertyName("last_contact_agent_name")]
    public string? LastContactAgentName { get; set; }

    [JsonPropertyName("sentiment")]
    public required SentimentAggregate Sentiment { get; set; }

    [JsonPropertyName("most_frustrated_conversations")]
    public IEnumerable<FrustratedConversationRef>? MostFrustratedConversations { get; set; }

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
    public virtual bool Equals(ConversationUserResponseModel? other)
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
            && ValueEquality.AreEqual(UserId, other.UserId)
            && ValueEquality.AreEqual(LastContactUnixSecs, other.LastContactUnixSecs)
            && ValueEquality.AreEqual(FirstContactUnixSecs, other.FirstContactUnixSecs)
            && ValueEquality.AreEqual(ConversationCount, other.ConversationCount)
            && ValueEquality.AreEqual(LastContactAgentId, other.LastContactAgentId)
            && ValueEquality.AreEqual(LastContactConversationId, other.LastContactConversationId)
            && ValueEquality.AreEqual(LastContactAgentName, other.LastContactAgentName)
            && ValueEquality.AreEqual(Sentiment, other.Sentiment)
            && ValueEquality.AreEqual(
                MostFrustratedConversations,
                other.MostFrustratedConversations
            )
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(UserId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LastContactUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(FirstContactUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ConversationCount);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LastContactAgentId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LastContactConversationId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LastContactAgentName);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Sentiment);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MostFrustratedConversations);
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
