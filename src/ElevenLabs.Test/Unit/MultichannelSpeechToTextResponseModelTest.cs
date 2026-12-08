using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.MultichannelSpeechToTextResponseModel</c>.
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
public class MultichannelSpeechToTextResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"transcripts\":[{\"language_code\":\"language_code\",\"language_probability\":4.13,\"text\":\"text\",\"words\":[{\"text\":\"text\",\"start\":6.94,\"end\":0.28,\"type\":\"word\",\"speaker_id\":\"speaker_id\",\"logprob\":2.27,\"characters\":[{\"text\":\"text\",\"start\":1.04,\"end\":3.63}],\"channel_index\":1}],\"channel_index\":3,\"additional_formats\":[{\"requested_format\":\"requested_format\",\"file_extension\":\"file_extension\",\"content_type\":\"content_type\",\"is_base64_encoded\":false,\"content\":\"content\"}],\"transcription_id\":\"transcription_id\",\"entities\":[{\"text\":\"text\",\"entity_type\":\"entity_type\",\"start_char\":0,\"end_char\":7}],\"audio_duration_secs\":9.66,\"edited_transcript\":{\"kind\":\"transcript\",\"text\":\"text\"},\"speaker_names\":{\"key\":\"speaker_names\"}}],\"transcription_id\":\"transcription_id\",\"audio_duration_secs\":4.88}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.MultichannelSpeechToTextResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.MultichannelSpeechToTextResponseModel did not round-trip."
        );
    }
}
