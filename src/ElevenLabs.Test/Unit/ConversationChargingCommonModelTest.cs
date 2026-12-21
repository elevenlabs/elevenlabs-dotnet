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
            "{\"dev_discount\":false,\"is_burst\":false,\"tier\":\"tier\",\"llm_usage\":{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":1,\"price\":6.29},\"input_cache_read\":{\"tokens\":1,\"price\":6.29},\"input_cache_write\":{\"tokens\":1,\"price\":6.29},\"output_total\":{\"tokens\":1,\"price\":6.29},\"output_total_reasoning_portion\":{\"tokens\":1,\"price\":6.29}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":1,\"price\":6.29},\"input_cache_read\":{\"tokens\":1,\"price\":6.29},\"input_cache_write\":{\"tokens\":1,\"price\":6.29},\"output_total\":{\"tokens\":1,\"price\":6.29},\"output_total_reasoning_portion\":{\"tokens\":1,\"price\":6.29}}}}},\"llm_price\":6.22,\"llm_charge\":10,\"call_charge\":2,\"platform_charge\":0,\"platform_usage\":{\"category_usage\":{\"key\":{\"credits\":5,\"price\":5.69,\"quantity\":6.17}}},\"platform_price\":7.02,\"free_minutes_consumed\":2.65,\"free_llm_dollars_consumed\":6.1,\"tts_usage\":{\"primary_tts_model\":\"primary_tts_model\",\"total_audio_output_seconds\":5.71,\"total_characters\":2,\"per_voice_usage\":[{\"voice_id\":\"voice_id\",\"audio_output_seconds\":9.49}]},\"asr_usage\":{\"asr_model\":\"asr_model\",\"total_transcription_calls\":7,\"total_audio_input_seconds\":7.37},\"analysis\":{\"total\":{\"price\":0.44,\"charge\":7,\"runs\":4,\"price_per_feature\":{\"key\":2.04},\"charge_per_feature\":{\"key\":10}},\"last_run\":{\"price\":9.91,\"charge\":8,\"price_per_feature\":{\"key\":1.66},\"charge_per_feature\":{\"key\":10}}},\"voice_surcharge_charge\":1}";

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
