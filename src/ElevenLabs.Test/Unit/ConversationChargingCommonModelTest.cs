using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ConversationChargingCommonModel</c>.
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
public class ConversationChargingCommonModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"dev_discount\":true,\"is_burst\":false,\"tier\":\"tier\",\"llm_usage\":{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":6,\"price\":1.7},\"input_cache_read\":{\"tokens\":6,\"price\":1.7},\"input_cache_write\":{\"tokens\":6,\"price\":1.7},\"output_total\":{\"tokens\":6,\"price\":1.7},\"output_total_reasoning_portion\":{\"tokens\":6,\"price\":1.7}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":6,\"price\":1.7},\"input_cache_read\":{\"tokens\":6,\"price\":1.7},\"input_cache_write\":{\"tokens\":6,\"price\":1.7},\"output_total\":{\"tokens\":6,\"price\":1.7},\"output_total_reasoning_portion\":{\"tokens\":6,\"price\":1.7}}}}},\"llm_price\":2.51,\"llm_charge\":6,\"call_charge\":10,\"platform_charge\":2,\"platform_usage\":{\"category_usage\":{\"key\":{\"credits\":0,\"price\":5.21,\"quantity\":5.69}}},\"platform_price\":6.17,\"free_minutes_consumed\":7.02,\"free_llm_dollars_consumed\":2.65,\"tts_usage\":{\"primary_tts_model\":\"primary_tts_model\",\"total_audio_output_seconds\":6.1,\"total_characters\":6,\"per_voice_usage\":[{\"voice_id\":\"voice_id\",\"audio_output_seconds\":2.68}]},\"asr_usage\":{\"asr_model\":\"asr_model\",\"total_transcription_calls\":10,\"total_audio_input_seconds\":7.21},\"analysis\":{\"total\":{\"price\":7.37,\"charge\":0,\"runs\":7,\"price_per_feature\":{\"key\":4.36},\"charge_per_feature\":{\"key\":2}},\"last_run\":{\"price\":9.52,\"charge\":10,\"price_per_feature\":{\"key\":7.51},\"charge_per_feature\":{\"key\":1}}},\"voice_surcharge_charge\":10}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ConversationChargingCommonModel>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ConversationChargingCommonModel did not round-trip."
        );
    }
}
