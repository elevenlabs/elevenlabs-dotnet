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

/// <summary>
/// A reseller-managed paid subscription, as the reseller can act on it.
///
/// Present only for a workspace the reseller actually sells to: untiered and
/// trial workspaces have no subscription to change or end, and are assigned to
/// instead.
/// </summary>
[Serializable]
public record ResellerWorkspaceSubscription : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("tier_id")]
    public required string TierId { get; set; }

    /// <value>Price frozen at grant for the current billing cadence, not the live catalog price.</value>
    [JsonPropertyName("subscription_price_usd")]
    public double? SubscriptionPriceUsd { get; set; }

    /// <value>Cadence being billed. None only for a subscription mid-provisioning.</value>
    [JsonPropertyName("billing_period")]
    public ResellerWorkspaceSubscriptionBillingPeriod? BillingPeriod { get; set; }

    /// <value>When the current period ends, and so when a deferred change lands.</value>
    [JsonPropertyName("billing_period_end_unix")]
    public required int BillingPeriodEndUnix { get; set; }

    /// <value>When the subscription ends. Set means a pending unassignment the reseller can still undo.</value>
    [JsonPropertyName("cancel_at_unix")]
    public int? CancelAtUnix { get; set; }

    /// <value>Tier this workspace drops to at the period boundary, if a downgrade is already scheduled.</value>
    [JsonPropertyName("pending_downgrade_tier")]
    public string? PendingDowngradeTier { get; set; }

    /// <value>When that scheduled downgrade takes effect.</value>
    [JsonPropertyName("pending_downgrade_at_unix")]
    public int? PendingDowngradeAtUnix { get; set; }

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
    public virtual bool Equals(ResellerWorkspaceSubscription? other)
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
            && ValueEquality.AreEqual(TierId, other.TierId)
            && ValueEquality.AreEqual(SubscriptionPriceUsd, other.SubscriptionPriceUsd)
            && ValueEquality.AreEqual(BillingPeriod, other.BillingPeriod)
            && ValueEquality.AreEqual(BillingPeriodEndUnix, other.BillingPeriodEndUnix)
            && ValueEquality.AreEqual(CancelAtUnix, other.CancelAtUnix)
            && ValueEquality.AreEqual(PendingDowngradeTier, other.PendingDowngradeTier)
            && ValueEquality.AreEqual(PendingDowngradeAtUnix, other.PendingDowngradeAtUnix)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(TierId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(SubscriptionPriceUsd);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(BillingPeriod);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(BillingPeriodEndUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CancelAtUnix);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PendingDowngradeTier);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PendingDowngradeAtUnix);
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
