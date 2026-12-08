using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ClientToolResultItem</c>.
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
public class ClientToolResultItemTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"type\":\"client_tool_result\",\"tool_call_id\":\"tool_call_id\",\"result\":\"result\",\"is_error\":false,\"error_type\":\"user_rejected\",\"files\":[{\"type\":\"file\",\"source\":{\"type\":\"base64\",\"filename\":\"filename\",\"media_type\":\"image/png\",\"data\":\"data\"}}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ClientToolResultItem>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ClientToolResultItem did not round-trip."
        );
    }
}
