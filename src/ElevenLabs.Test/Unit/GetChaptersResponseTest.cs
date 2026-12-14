using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.GetChaptersResponse</c>.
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
public class GetChaptersResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"chapters\":[{\"chapter_id\":\"chapter_id\",\"name\":\"name\",\"last_conversion_date_unix\":6,\"conversion_progress\":1.86,\"can_be_downloaded\":false,\"state\":\"default\",\"has_video\":false,\"has_visual_content\":false,\"voice_ids\":[\"voice_ids\"],\"statistics\":{\"characters_unconverted\":5,\"characters_converted\":9,\"paragraphs_converted\":1,\"paragraphs_unconverted\":8,\"credits_needed_to_convert\":4,\"voice_statistics\":[{\"project_voice_ref_id\":\"project_voice_ref_id\",\"characters_unconverted\":10,\"characters_converted\":3,\"credits_needed_to_convert\":3}]},\"last_conversion_error\":\"last_conversion_error\"}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.GetChaptersResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.GetChaptersResponse did not round-trip."
        );
    }
}
