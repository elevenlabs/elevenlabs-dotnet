using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.Agents.SubmitCampaignRequest</c>.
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
public class SubmitCampaignRequestTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"call_name\":\"call_name\",\"agent_id\":\"agent_id\",\"recipients\":[{\"phone_number\":\"phone_number\",\"phone_numbers\":[\"phone_numbers\"],\"whatsapp_user_id\":\"whatsapp_user_id\",\"id\":\"id\",\"timezone_override\":\"timezone_override\",\"conversation_initiation_client_data\":{\"conversation_config_override\":{\"asr\":{\"keywords\":[\"keywords\"]},\"turn\":{\"soft_timeout_config\":{\"message\":\"message\",\"additional_soft_timeout_messages\":[\"additional_soft_timeout_messages\"]},\"noisy_environment_message\":\"noisy_environment_message\"},\"tts\":{\"model_id\":\"eleven_turbo_v2\",\"voice_id\":\"voice_id\",\"supported_voices\":[{\"label\":\"label\",\"voice_id\":\"voice_id\",\"description\":\"description\",\"language\":\"language\",\"model_family\":\"turbo\",\"optimize_streaming_latency\":2,\"stability\":0.79,\"speed\":1.05,\"similarity_boost\":0.35,\"clone_strength\":0.78,\"gain_db\":-6.91}],\"stability\":6.35,\"speed\":2.86,\"similarity_boost\":0.7,\"clone_strength\":2.24,\"gain_db\":8.49,\"pronunciation_dictionary_locators\":[{\"pronunciation_dictionary_id\":\"pronunciation_dictionary_id\",\"version_id\":\"version_id\"}]},\"conversation\":{\"text_only\":true,\"max_duration_seconds\":6},\"agent\":{\"first_message\":\"first_message\",\"language\":\"language\",\"max_conversation_duration_message\":\"max_conversation_duration_message\",\"prompt\":{\"prompt\":\"prompt\",\"llm\":\"gpt-4o-mini\",\"reasoning_effort\":\"none\",\"tool_ids\":[\"tool_ids\"],\"tool_ids_strict\":true,\"native_mcp_server_ids\":[\"native_mcp_server_ids\"],\"knowledge_base\":[{\"type\":\"file\",\"name\":\"name\",\"id\":\"id\",\"usage_mode\":\"prompt\"}]}}},\"custom_llm_extra_body\":{\"key\":{}},\"user_id\":\"user_id\",\"source_info\":{\"source\":\"unknown\",\"version\":\"version\"},\"branch_id\":\"branch_id\",\"environment\":\"environment\",\"starting_workflow_node_id\":\"starting_workflow_node_id\",\"procedure_ids\":[\"procedure_ids\"],\"start_procedure_ids\":[\"start_procedure_ids\"],\"dynamic_variables\":{\"key\":{}}}}],\"scheduled_time_unix\":7,\"timezone\":\"timezone\",\"branch_id\":\"branch_id\",\"environment\":\"environment\",\"target_concurrency_limit\":6,\"idempotency_key\":\"idempotency_key\",\"policy\":{\"timezone\":\"UTC\",\"retry\":{\"retry_delay_seconds\":600,\"max_short_retries\":1,\"max_total_calls\":6,\"max_callbacks\":2,\"max_redirects\":2,\"interval_placement\":\"start\",\"rotate_step_seconds\":900,\"max_consecutive_failures_per_number\":18},\"calling_periods\":[{\"weekdays\":[6],\"intervals\":[{\"start\":\"18:22\",\"end\":\"24:00\"}]}],\"date_overrides\":[{\"start_date\":\"2023-01-18\",\"end_date\":\"2023-05-02\",\"intervals\":[{\"start\":\"18:22\",\"end\":\"24:00\"}],\"name\":\"name\"}],\"data_collection\":{\"callback_time\":\"callback_time\",\"redirect_phone_number\":\"redirect_phone_number\",\"stop\":\"stop\",\"mappings\":{\"key\":\"mappings\"}},\"followup_context\":{\"call_type\":true,\"previous_conversation_id\":true,\"previous_summary\":true,\"previous_transcript\":true}},\"variant\":\"simple\",\"channel_config\":{\"channel\":\"phone\",\"agent_phone_number_id\":\"agent_phone_number_id\",\"mode_config\":{\"ringing_timeout_secs\":60,\"twilio_call_recording_enabled\":false,\"twilio_machine_detection\":{\"mode\":\"enable\",\"actions\":[{\"action\":\"hang_up\",\"answered_by\":[\"human\"]}]},\"mode\":\"voice\"}}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.Agents.SubmitCampaignRequest>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.Agents.SubmitCampaignRequest did not round-trip."
        );
    }
}
