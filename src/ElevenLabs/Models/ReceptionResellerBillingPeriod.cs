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
public record ReceptionResellerBillingPeriod : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("billing_cycle_id")]
    public required string BillingCycleId { get; set; }

    /// <value>An annual term has one period per monthly allowance.</value>
    [JsonPropertyName("billing_period")]
    public BillingPeriod? BillingPeriod { get; set; }

    [JsonPropertyName("start_unix")]
    public required int StartUnix { get; set; }

    /// <value>When the period closed; earlier than scheduled after a tier change.</value>
    [JsonPropertyName("end_unix")]
    public required int EndUnix { get; set; }

    /// <value>Why a period ended. Stripe values map from ``invoice.billing_reason``.</value>
    [JsonPropertyName("closed_by")]
    public required ReceptionGrantReason ClosedBy { get; set; }

    [JsonPropertyName("tier")]
    public required ResellerPeriodTier Tier { get; set; }

    [JsonPropertyName("counters")]
    public required ResellerPeriodCounters Counters { get; set; }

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
    public virtual bool Equals(ReceptionResellerBillingPeriod? other)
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
            && ValueEquality.AreEqual(BillingCycleId, other.BillingCycleId)
            && ValueEquality.AreEqual(BillingPeriod, other.BillingPeriod)
            && ValueEquality.AreEqual(StartUnix, other.StartUnix)
            && ValueEquality.AreEqual(EndUnix, other.EndUnix)
            && ValueEquality.AreEqual(ClosedBy, other.ClosedBy)
            && ValueEquality.AreEqual(Tier, other.Tier)
            && ValueEquality.AreEqual(Counters, other.Counters)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(BillingCycleId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(BillingPeriod);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(StartUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EndUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ClosedBy);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Tier);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Counters);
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
