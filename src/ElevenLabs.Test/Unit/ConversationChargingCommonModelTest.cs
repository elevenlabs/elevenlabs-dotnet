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
            "{\"dev_discount\":true,\"is_burst\":false,\"tier\":\"tier\",\"llm_usage\":{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":8,\"price\":5.05},\"input_cache_read\":{\"tokens\":8,\"price\":5.05},\"input_cache_write\":{\"tokens\":8,\"price\":5.05},\"output_total\":{\"tokens\":8,\"price\":5.05},\"output_total_reasoning_portion\":{\"tokens\":8,\"price\":5.05}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":8,\"price\":5.05},\"input_cache_read\":{\"tokens\":8,\"price\":5.05},\"input_cache_write\":{\"tokens\":8,\"price\":5.05},\"output_total\":{\"tokens\":8,\"price\":5.05},\"output_total_reasoning_portion\":{\"tokens\":8,\"price\":5.05}}}}},\"llm_price\":8.43,\"llm_charge\":1,\"call_charge\":3,\"platform_charge\":1,\"platform_usage\":{\"category_usage\":{\"key\":{\"credits\":1,\"price\":7.42,\"quantity\":9.38}}},\"platform_price\":4.34,\"free_minutes_consumed\":9.48,\"free_llm_dollars_consumed\":6.95,\"tts_usage\":{\"primary_tts_model\":\"primary_tts_model\",\"total_audio_output_seconds\":0.9,\"total_characters\":6,\"per_voice_usage\":[{\"voice_id\":\"voice_id\",\"audio_output_seconds\":8.22}]},\"asr_usage\":{\"asr_model\":\"asr_model\",\"total_transcription_calls\":10,\"total_audio_input_seconds\":5.72},\"analysis\":{\"total\":{\"price\":3.45,\"charge\":1,\"runs\":4,\"price_per_feature\":{\"key\":3.57},\"charge_per_feature\":{\"key\":5}},\"last_run\":{\"price\":5.35,\"charge\":7,\"price_per_feature\":{\"key\":4.36},\"charge_per_feature\":{\"key\":7}}},\"voice_surcharge_charge\":5}";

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
