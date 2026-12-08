using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.PartialTranscript</c>.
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
public class PartialTranscriptTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"message_type\":\"partial_transcript\",\"channel_index\":6,\"text\":\"text\",\"turn_probability\":4.87,\"language_code\":\"language_code\",\"words\":[{\"text\":\"text\",\"start\":7.67,\"end\":3.17,\"type\":\"word\",\"speaker_id\":\"speaker_id\",\"logprob\":7.3,\"characters\":[{\"text\":\"text\",\"start\":2.6,\"end\":0.11}],\"channel_index\":8}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.PartialTranscript>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.PartialTranscript did not round-trip."
        );
    }
}
