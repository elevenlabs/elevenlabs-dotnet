using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.WelcomeEmailPreview</c>.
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
public class WelcomeEmailPreviewTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"brand_values\":{\"key\":\"brand_values\"},\"from_line\":\"from_line\",\"product_name\":\"product_name\",\"logo_url\":\"logo_url\",\"brand_color\":\"brand_color\",\"button_text_color\":\"button_text_color\"}";

        var instance = TestJson.Deserialize<global::ElevenLabs.WelcomeEmailPreview>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.WelcomeEmailPreview did not round-trip."
        );
    }
}
