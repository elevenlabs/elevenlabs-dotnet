using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.BulkOperationResponse</c>.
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
public class BulkOperationResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"batch_id\":\"batch_id\",\"operation\":\"operation\",\"status\":\"pending\",\"error\":{\"code\":\"code\",\"message\":\"message\"},\"counts\":{\"total\":3,\"succeeded\":5,\"failed\":5,\"pending\":2},\"created_at_unix\":4,\"updated_at_unix\":10,\"completed_at_unix\":6,\"rows\":[{\"row\":7,\"status\":\"pending\",\"workspace_id\":\"workspace_id\",\"error\":{\"code\":\"code\",\"message\":\"message\"},\"result\":{\"key\":{}}}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.BulkOperationResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.BulkOperationResponse did not round-trip."
        );
    }
}
