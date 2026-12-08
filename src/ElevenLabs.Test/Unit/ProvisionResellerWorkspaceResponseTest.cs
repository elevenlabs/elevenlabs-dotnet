using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ProvisionResellerWorkspaceResponse</c>.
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
public class ProvisionResellerWorkspaceResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"workspace_id\":\"workspace_id\",\"business_name\":\"business_name\",\"billing_tier\":\"billing_tier\",\"receptionist_count\":8,\"calls_last_30_days\":8,\"created_at_unix\":10,\"subscription\":{\"tier_id\":\"tier_id\",\"subscription_price_usd\":0.47,\"billing_period\":\"monthly_period\",\"billing_period_end_unix\":2,\"cancel_at_unix\":8,\"pending_downgrade_tier\":\"pending_downgrade_tier\",\"pending_downgrade_at_unix\":9},\"charge_customer\":false,\"can_delete\":true,\"has_payment_issue\":false,\"owner_email\":\"owner_email\",\"onboarding_completed_at_unix\":4,\"metadata\":{\"key\":\"metadata\"},\"member_results\":[{\"email\":\"email\",\"outcome\":\"invited\",\"error_status\":\"error_status\"}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ProvisionResellerWorkspaceResponse>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ProvisionResellerWorkspaceResponse did not round-trip."
        );
    }
}
