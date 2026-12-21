using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ReceptionConversationsPage</c>.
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
public class ReceptionConversationsPageTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"conversations\":[{\"conversation_id\":\"conversation_id\",\"workspace_id\":\"workspace_id\",\"agent_id\":\"agent_id\",\"channel\":\"phone\",\"direction\":\"inbound\",\"call_sid\":\"call_sid\",\"status\":\"initiated\",\"start_time_unix_secs\":2,\"call_duration_secs\":3,\"usage\":{\"channels\":[{\"channel\":\"phone\",\"quantity\":2.56}],\"llm_tokens\":[{\"charge_type\":\"llm_input_tokens\",\"model\":\"gpt-4o-mini\",\"quantity\":9.66}],\"state\":\"within_allowance\"},\"analysis\":{\"title\":\"title\",\"summary\":\"summary\",\"intent\":\"intent\",\"priority\":\"emergency\",\"is_spam\":false}}],\"next_cursor\":\"next_cursor\",\"has_more\":true}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ReceptionConversationsPage>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ReceptionConversationsPage did not round-trip."
        );
    }
}
