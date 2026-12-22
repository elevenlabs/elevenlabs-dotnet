using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ReceptionConversationDetail</c>.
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
public class ReceptionConversationDetailTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"conversation_id\":\"conversation_id\",\"workspace_id\":\"workspace_id\",\"agent_id\":\"agent_id\",\"channel\":\"phone\",\"direction\":\"inbound\",\"call_sid\":\"call_sid\",\"status\":\"initiated\",\"start_time_unix_secs\":8,\"call_duration_secs\":1,\"usage\":{\"channels\":[{\"channel\":\"phone\",\"quantity\":2.56}],\"llm_tokens\":[{\"charge_type\":\"llm_input_tokens\",\"model\":\"gpt-4o-mini\",\"quantity\":9.66}],\"state\":\"within_allowance\"},\"analysis\":{\"title\":\"title\",\"summary\":\"summary\",\"intent\":\"intent\",\"priority\":\"emergency\",\"is_spam\":false},\"recording_available\":false,\"transcript\":[{\"role\":\"receptionist\",\"message\":\"message\",\"time_in_call_secs\":2}],\"messages\":[{\"message_id\":\"message_id\",\"body\":\"body\",\"from_name\":\"from_name\",\"from_phone\":\"from_phone\",\"phone_verified\":false,\"label\":\"label\",\"priority\":\"emergency\",\"created_at_unix\":10}],\"knowledge_gaps\":[{\"knowledge_gap_id\":\"knowledge_gap_id\",\"question\":\"question\",\"answer\":\"answer\",\"status\":\"open\",\"created_at_unix\":6}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ReceptionConversationDetail>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ReceptionConversationDetail did not round-trip."
        );
    }
}
