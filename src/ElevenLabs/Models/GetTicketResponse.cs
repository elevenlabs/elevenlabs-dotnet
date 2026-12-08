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
public record GetTicketResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("subject")]
    public required string Subject { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("status")]
    public required TicketStatus Status { get; set; }

    [JsonPropertyName("priority")]
    public TicketPriority? Priority { get; set; }

    [JsonPropertyName("requester")]
    public required TicketRequesterResponse Requester { get; set; }

    [JsonPropertyName("tag_ids")]
    public IEnumerable<string> TagIds { get; set; } = new List<string>();

    [JsonPropertyName("assignee")]
    public GetTicketResponseAssignee? Assignee { get; set; }

    [JsonPropertyName("secondary_assignee")]
    public GetTicketResponseSecondaryAssignee? SecondaryAssignee { get; set; }

    [JsonPropertyName("subscribers")]
    public IEnumerable<TicketSubscriberResponse> Subscribers { get; set; } =
        new List<TicketSubscriberResponse>();

    [JsonPropertyName("sla")]
    public TicketSlaSummaryResponse? Sla { get; set; }

    [JsonPropertyName("deadline_at_unix_secs")]
    public int? DeadlineAtUnixSecs { get; set; }

    [JsonPropertyName("created_at_unix_secs")]
    public required int CreatedAtUnixSecs { get; set; }

    [JsonPropertyName("updated_at_unix_secs")]
    public required int UpdatedAtUnixSecs { get; set; }

    [JsonPropertyName("events")]
    public IEnumerable<GetTicketResponseEventsItem> Events { get; set; } =
        new List<GetTicketResponseEventsItem>();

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
    public virtual bool Equals(GetTicketResponse? other)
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
            && ValueEquality.AreEqual(Subject, other.Subject)
            && ValueEquality.AreEqual(Description, other.Description)
            && ValueEquality.AreEqual(Status, other.Status)
            && ValueEquality.AreEqual(Priority, other.Priority)
            && ValueEquality.AreEqual(Requester, other.Requester)
            && ValueEquality.AreEqual(TagIds, other.TagIds)
            && ValueEquality.AreEqual(Assignee, other.Assignee)
            && ValueEquality.AreEqual(SecondaryAssignee, other.SecondaryAssignee)
            && ValueEquality.AreEqual(Subscribers, other.Subscribers)
            && ValueEquality.AreEqual(Sla, other.Sla)
            && ValueEquality.AreEqual(DeadlineAtUnixSecs, other.DeadlineAtUnixSecs)
            && ValueEquality.AreEqual(CreatedAtUnixSecs, other.CreatedAtUnixSecs)
            && ValueEquality.AreEqual(UpdatedAtUnixSecs, other.UpdatedAtUnixSecs)
            && ValueEquality.AreEqual(Events, other.Events)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Id);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Subject);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Description);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Status);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Priority);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Requester);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TagIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Assignee);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(SecondaryAssignee);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Subscribers);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Sla);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DeadlineAtUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CreatedAtUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(UpdatedAtUnixSecs);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Events);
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
