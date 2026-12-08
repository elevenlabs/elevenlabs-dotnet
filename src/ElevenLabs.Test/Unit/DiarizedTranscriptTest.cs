using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.DiarizedTranscript</c>.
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
public class DiarizedTranscriptTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"message_type\":\"diarized_transcript\",\"channel_index\":0,\"segment_index\":10,\"text\":\"text\",\"words\":[{\"text\":\"text\",\"start\":9.72,\"end\":6.09,\"type\":\"word\",\"speaker_id\":\"speaker_id\",\"logprob\":1.39,\"characters\":[{\"text\":\"text\",\"start\":3.43,\"end\":7.38}],\"channel_index\":4}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.DiarizedTranscript>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.DiarizedTranscript did not round-trip."
        );
    }
}
