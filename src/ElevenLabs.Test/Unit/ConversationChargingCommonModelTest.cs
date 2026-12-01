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
            "{\"dev_discount\":false,\"is_burst\":false,\"tier\":\"tier\",\"llm_usage\":{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":3,\"price\":8.43},\"input_cache_read\":{\"tokens\":3,\"price\":8.43},\"input_cache_write\":{\"tokens\":3,\"price\":8.43},\"output_total\":{\"tokens\":3,\"price\":8.43},\"output_total_reasoning_portion\":{\"tokens\":3,\"price\":8.43}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":3,\"price\":8.43},\"input_cache_read\":{\"tokens\":3,\"price\":8.43},\"input_cache_write\":{\"tokens\":3,\"price\":8.43},\"output_total\":{\"tokens\":3,\"price\":8.43},\"output_total_reasoning_portion\":{\"tokens\":3,\"price\":8.43}}}}},\"llm_price\":4.47,\"llm_charge\":4,\"call_charge\":8,\"platform_charge\":5,\"platform_usage\":{\"category_usage\":{\"key\":{\"credits\":8,\"price\":2.41,\"quantity\":6.2}}},\"platform_price\":6.16,\"free_minutes_consumed\":4.06,\"free_llm_dollars_consumed\":0.09,\"tts_usage\":{\"primary_tts_model\":\"primary_tts_model\",\"total_audio_output_seconds\":6.11,\"total_characters\":0,\"per_voice_usage\":[{\"voice_id\":\"voice_id\",\"audio_output_seconds\":3.2}]},\"asr_usage\":{\"asr_model\":\"asr_model\",\"total_transcription_calls\":3,\"total_audio_input_seconds\":9.79},\"analysis\":{\"total\":{\"price\":8.98,\"charge\":10,\"runs\":5,\"price_per_feature\":{\"key\":5.33},\"charge_per_feature\":{\"key\":10}},\"last_run\":{\"price\":0.35,\"charge\":2,\"price_per_feature\":{\"key\":7.64},\"charge_per_feature\":{\"key\":9}}},\"voice_surcharge_charge\":5}";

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
