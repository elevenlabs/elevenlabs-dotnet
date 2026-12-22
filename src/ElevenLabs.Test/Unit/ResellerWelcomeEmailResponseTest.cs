using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ResellerWelcomeEmailResponse</c>.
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
public class ResellerWelcomeEmailResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"copy\":{\"details_table\":[{\"label\":[{\"type\":\"text\",\"value\":\"value\"}],\"value\":[{\"type\":\"text\",\"value\":\"value\"}]}],\"subject\":[{\"type\":\"text\",\"value\":\"value\"}],\"heading\":[{\"type\":\"text\",\"value\":\"value\"}],\"greeting\":[{\"type\":\"text\",\"value\":\"value\"}],\"intro\":[{\"type\":\"text\",\"value\":\"value\"}],\"body\":[{\"type\":\"text\",\"value\":\"value\"}],\"cta_label\":[{\"type\":\"text\",\"value\":\"value\"}],\"closing\":[{\"type\":\"text\",\"value\":\"value\"}]},\"is_default\":false,\"language\":\"en\",\"allowed_placeholders\":[\"allowed_placeholders\"],\"preview\":{\"brand_values\":{\"key\":\"brand_values\"},\"from_line\":\"from_line\",\"product_name\":\"product_name\",\"logo_url\":\"logo_url\",\"brand_color\":\"brand_color\",\"button_text_color\":\"button_text_color\"}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ResellerWelcomeEmailResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ResellerWelcomeEmailResponse did not round-trip."
        );
    }
}
