using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ReceptionResellerWorkspacesBillingPeriodsResponse</c>.
/// </summary>
/// <remarks>
/// Asserts the wire document the model was built from comes back out of it unchanged — not merely
/// that serialization runs. Starting from JSON rather than from a constructed instance is what
/// makes one emitter cover both output modes: the legacy positional record and the fernMode
/// `required`/`init` record are constructed differently but deserialize from the same document, so
/// nothing here has to know which shape it is looking at. It is also the stronger assertion, since
/// a property whose C# name diverges from its wire name fails this and would pass a test that only
/// compared an instance to itself.
/// </remarks>
[TestFixture]
public class ReceptionResellerWorkspacesBillingPeriodsResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"workspaces\":[{\"workspace_id\":\"workspace_id\",\"business_name\":\"business_name\",\"metadata\":{\"key\":\"metadata\"},\"periods\":[{\"billing_cycle_id\":\"billing_cycle_id\",\"billing_period\":\"monthly_period\",\"start_unix\":8,\"end_unix\":3,\"closed_by\":\"new_subscription\",\"tier\":{\"tier_id\":\"tier_id\",\"tier_name\":\"tier_name\",\"credits\":5.52,\"channel_pools\":[{\"channels\":[\"phone\"],\"included_units\":7.54}]},\"counters\":{\"credits_used\":7.83,\"overage_credits\":8.68,\"channel_pools\":[{\"channels\":[\"phone\"],\"units_used\":0.45}]}}]}],\"next_cursor\":\"next_cursor\",\"has_more\":false}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.ReceptionResellerWorkspacesBillingPeriodsResponse>(
                wire
            );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ReceptionResellerWorkspacesBillingPeriodsResponse did not round-trip."
        );
    }
}
