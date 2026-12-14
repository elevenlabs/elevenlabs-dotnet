using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.GetConversationsPageResponseModel</c>.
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
public class GetConversationsPageResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"conversations\":[{\"agent_id\":\"agent_id\",\"branch_id\":\"branch_id\",\"version_id\":\"version_id\",\"agent_name\":\"agent_name\",\"conversation_id\":\"conversation_id\",\"start_time_unix_secs\":8,\"call_duration_secs\":2,\"cost\":7,\"cost_fiat\":3.67,\"message_count\":6,\"user_message_count\":2,\"agent_message_count\":8,\"status\":\"initiated\",\"termination_reason\":\"termination_reason\",\"call_successful\":\"success\",\"call_success_score\":9.32,\"transcript_summary\":\"transcript_summary\",\"call_summary_title\":\"call_summary_title\",\"main_language\":\"main_language\",\"conversation_initiation_source\":\"unknown\",\"tool_names\":[\"tool_names\"],\"direction\":\"inbound\",\"user_phone_number\":\"user_phone_number\",\"agent_phone_number\":\"agent_phone_number\",\"rating\":0.59,\"sentiment_analysis\":{\"overall_label\":\"positive\",\"overall_sentiment_score\":-0.43,\"overall_frustration_score\":0.68,\"min_user_sentiment_score\":0.63,\"max_user_frustration_score\":0.93,\"num_scored_user_turns\":10},\"data_collection_results\":{\"key\":{}},\"evaluation_criteria_results\":{\"key\":{\"result\":\"success\",\"score\":3,\"max_score\":8}},\"tag_ids\":[\"tag_ids\"]}],\"next_cursor\":\"next_cursor\",\"has_more\":false}";

        var instance = TestJson.Deserialize<global::ElevenLabs.GetConversationsPageResponseModel>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.GetConversationsPageResponseModel did not round-trip."
        );
    }
}
