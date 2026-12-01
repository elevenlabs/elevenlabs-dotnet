using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.AttentionPageResponse</c>.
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
public class AttentionPageResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"attention\":[{\"attention_id\":\"attention_id\",\"campaign_id\":\"campaign_id\",\"reason\":\"reason\",\"detail\":\"detail\",\"status\":\"open\",\"retryable\":true,\"resolution\":\"resolution\",\"created_at_unix\":9,\"updated_at_unix\":10}],\"next_cursor\":\"next_cursor\",\"has_more\":false}";

        var instance = TestJson.Deserialize<global::ElevenLabs.AttentionPageResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.AttentionPageResponse did not round-trip."
        );
    }
}
