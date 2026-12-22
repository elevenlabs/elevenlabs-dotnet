using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.CampaignCallsResponse</c>.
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
public class CampaignCallsResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"calls\":[{\"intent_id\":\"intent_id\",\"lead_id\":\"lead_id\",\"intent_type\":\"initial\",\"cold_attempt\":10,\"status\":\"queued\",\"phone_number\":\"phone_number\",\"scheduled_time_unix\":4,\"conversation_id\":\"conversation_id\",\"outcome\":\"pending\",\"call_result\":\"answered\",\"outcome_at_unix\":9,\"decision_disposition\":\"completed\",\"collected_dynamic_variables\":{\"key\":{}},\"delivery\":{\"status\":\"pending\",\"stage\":\"queued\",\"sent_at_unix\":1,\"delivered_at_unix\":1,\"read_at_unix\":3,\"replied_at_unix\":3,\"failed_at_unix\":10,\"error_message\":\"error_message\"}}],\"next_cursor\":\"next_cursor\",\"has_more\":true}";

        var instance = TestJson.Deserialize<global::ElevenLabs.CampaignCallsResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.CampaignCallsResponse did not round-trip."
        );
    }
}
