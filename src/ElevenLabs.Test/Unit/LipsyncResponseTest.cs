using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.LipsyncResponse</c>.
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
public class LipsyncResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"lipsync_id\":\"lipsync_id\",\"status\":\"preparing\",\"model_id\":\"model_id\",\"reference\":\"reference\",\"duration_s\":0.51,\"outputs\":{\"synced_video\":\"synced_video\"},\"error\":{\"code\":\"code\",\"message\":\"message\",\"retryable\":true},\"created_at\":\"2023-05-03T18:50:58.303Z\",\"completed_at\":\"2023-07-20T21:03:51.582Z\",\"expires_at\":\"2023-07-20T21:03:51.582Z\"}";

        var instance = TestJson.Deserialize<global::ElevenLabs.LipsyncResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.LipsyncResponse did not round-trip."
        );
    }
}
