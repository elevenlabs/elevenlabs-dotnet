using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.Reception.ResellerWelcomeCopyRequest</c>.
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
public class ResellerWelcomeCopyRequestTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"details_table\":[{\"label\":[{\"type\":\"text\",\"value\":\"value\"}],\"value\":[{\"type\":\"text\",\"value\":\"value\"}]}],\"subject\":[{\"type\":\"text\",\"value\":\"value\"}],\"heading\":[{\"type\":\"text\",\"value\":\"value\"}],\"greeting\":[{\"type\":\"text\",\"value\":\"value\"}],\"intro\":[{\"type\":\"text\",\"value\":\"value\"}],\"body\":[{\"type\":\"text\",\"value\":\"value\"}],\"cta_label\":[{\"type\":\"text\",\"value\":\"value\"}],\"closing\":[{\"type\":\"text\",\"value\":\"value\"}]}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.Reception.ResellerWelcomeCopyRequest>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.Reception.ResellerWelcomeCopyRequest did not round-trip."
        );
    }
}
