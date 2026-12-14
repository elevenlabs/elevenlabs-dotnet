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
            "{\"dev_discount\":false,\"is_burst\":false,\"tier\":\"tier\",\"llm_usage\":{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":10,\"price\":8.98},\"input_cache_read\":{\"tokens\":10,\"price\":8.98},\"input_cache_write\":{\"tokens\":10,\"price\":8.98},\"output_total\":{\"tokens\":10,\"price\":8.98},\"output_total_reasoning_portion\":{\"tokens\":10,\"price\":8.98}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":10,\"price\":8.98},\"input_cache_read\":{\"tokens\":10,\"price\":8.98},\"input_cache_write\":{\"tokens\":10,\"price\":8.98},\"output_total\":{\"tokens\":10,\"price\":8.98},\"output_total_reasoning_portion\":{\"tokens\":10,\"price\":8.98}}}}},\"llm_price\":0.72,\"llm_charge\":10,\"call_charge\":5,\"platform_charge\":3,\"platform_usage\":{\"category_usage\":{\"key\":{\"credits\":10,\"price\":9.79,\"quantity\":9.12}}},\"platform_price\":4.11,\"free_minutes_consumed\":6.52,\"free_llm_dollars_consumed\":5.1,\"tts_usage\":{\"primary_tts_model\":\"primary_tts_model\",\"total_audio_output_seconds\":6.67,\"total_characters\":9,\"per_voice_usage\":[{\"voice_id\":\"voice_id\",\"audio_output_seconds\":7.65}]},\"asr_usage\":{\"asr_model\":\"asr_model\",\"total_transcription_calls\":2,\"total_audio_input_seconds\":7.83},\"analysis\":{\"total\":{\"price\":8.61,\"charge\":0,\"runs\":0,\"price_per_feature\":{\"key\":3.82},\"charge_per_feature\":{\"key\":8}},\"last_run\":{\"price\":5.13,\"charge\":2,\"price_per_feature\":{\"key\":2.01},\"charge_per_feature\":{\"key\":7}}},\"voice_surcharge_charge\":6}";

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
