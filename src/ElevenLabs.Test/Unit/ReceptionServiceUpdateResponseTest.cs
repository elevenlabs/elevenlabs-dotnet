using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ReceptionServiceUpdateResponse</c>.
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
public class ReceptionServiceUpdateResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"service\":{\"pricing_mode\":\"fixed\",\"intake_questions\":[{\"id\":\"intakeq_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"label\":\"in fugiat est r\",\"kind\":\"text\",\"options\":[\"utpariatur o\"],\"required\":true,\"is_active\":true}],\"groups\":[{\"label\":\"culpa\",\"rank\":8}],\"ungrouped_rank\":1,\"name\":\"eavelit e\",\"description\":\"voluptate r\",\"variants\":[{\"id\":\"variant_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"duration_minutes\":60,\"price\":6.54,\"is_active\":true}],\"kind\":\"classic\",\"buffer_minutes\":15,\"service_location\":\"business\",\"add_ons\":[{\"id\":\"addon_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"name\":\"aute ad Dui\",\"description\":\"labore velit \",\"add_duration_minutes\":10,\"add_price\":5}],\"max_participants\":137,\"capacity\":9,\"is_active\":true,\"any_staff_member\":true,\"staff_ids\":[\"staff_ids\"],\"asset_ids\":[\"asset_ids\"],\"advance_booking_minutes\":10080,\"location_ids\":[\"location_ids\"],\"display_on_booking_page\":true,\"travel_minutes\":15,\"travel_before\":true,\"travel_after\":true,\"promotions\":[{\"id\":\"promo_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"name\":\"laboris \",\"target\":\"service\",\"variant_id\":\"variant_id\",\"add_on_id\":\"add_on_id\",\"promotional_price\":35,\"days_of_week\":[5],\"start_date\":\"2026-12-01\",\"end_date\":\"2026-12-31\",\"is_active\":true}],\"id\":\"service_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"created_at_unix\":10,\"updated_at_unix\":10},\"has_affected_events\":false}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ReceptionServiceUpdateResponse>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ReceptionServiceUpdateResponse did not round-trip."
        );
    }
}
