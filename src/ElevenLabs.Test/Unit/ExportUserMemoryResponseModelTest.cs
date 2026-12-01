using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ExportUserMemoryResponseModel</c>.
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
public class ExportUserMemoryResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"agent_id\":\"agent_id\",\"user_id\":\"user_id\",\"exported_at_unix_secs\":0,\"entities\":[{\"id\":\"id\",\"name\":\"name\",\"type\":\"type\",\"is_user\":false,\"relations\":[{\"id\":\"id\",\"attribute\":\"attribute\",\"text\":\"text\",\"valid_from\":\"2023-12-13\",\"valid_to\":\"2023-12-13\",\"learned_at_unix_secs\":0,\"invalidated_at_unix_secs\":1,\"reference_count\":5,\"last_seen_conversation_id\":\"last_seen_conversation_id\"}],\"facts\":[{\"id\":\"id\",\"attribute\":\"attribute\",\"text\":\"text\",\"valid_from\":\"2023-12-13\",\"valid_to\":\"2023-12-13\",\"learned_at_unix_secs\":0,\"invalidated_at_unix_secs\":1,\"reference_count\":5,\"last_seen_conversation_id\":\"last_seen_conversation_id\"}],\"events\":[{\"id\":\"id\",\"attribute\":\"attribute\",\"text\":\"text\",\"valid_from\":\"2023-12-13\",\"valid_to\":\"2023-12-13\",\"learned_at_unix_secs\":0,\"invalidated_at_unix_secs\":1,\"reference_count\":5,\"last_seen_conversation_id\":\"last_seen_conversation_id\"}]}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ExportUserMemoryResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ExportUserMemoryResponseModel did not round-trip."
        );
    }
}
