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
            "{\"transcripts\":[{\"language_code\":\"language_code\",\"language_probability\":8.63,\"text\":\"text\",\"words\":[{\"text\":\"text\",\"start\":3.58,\"end\":9.81,\"type\":\"word\",\"speaker_id\":\"speaker_id\",\"logprob\":8.5,\"characters\":[{\"text\":\"text\",\"start\":5.67,\"end\":0.15}],\"channel_index\":10}],\"channel_index\":1,\"additional_formats\":[{\"requested_format\":\"requested_format\",\"file_extension\":\"file_extension\",\"content_type\":\"content_type\",\"is_base64_encoded\":true,\"content\":\"content\"}],\"transcription_id\":\"transcription_id\",\"entities\":[{\"text\":\"text\",\"entity_type\":\"entity_type\",\"start_char\":10,\"end_char\":7}],\"audio_duration_secs\":6.58,\"edited_transcript\":{\"kind\":\"transcript\",\"text\":\"text\"},\"speaker_names\":{\"key\":\"speaker_names\"}}],\"transcription_id\":\"transcription_id\",\"audio_duration_secs\":5.65}";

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
