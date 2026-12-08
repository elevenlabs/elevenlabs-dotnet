using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.GetConversationUsersPageResponseModel</c>.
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
public class GetConversationUsersPageResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"users\":[{\"user_id\":\"user_id\",\"last_contact_unix_secs\":7,\"first_contact_unix_secs\":3,\"conversation_count\":8,\"last_contact_agent_id\":\"last_contact_agent_id\",\"last_contact_conversation_id\":\"last_contact_conversation_id\",\"last_contact_agent_name\":\"last_contact_agent_name\",\"sentiment\":{\"scored_conversation_count\":8,\"positive_count\":6,\"neutral_count\":10,\"negative_count\":8,\"average_sentiment_score\":0.24,\"average_frustration_score\":2.54,\"recent_scored_conversation_count\":5,\"recent_positive_count\":1,\"recent_neutral_count\":0,\"recent_negative_count\":8,\"recent_average_sentiment_score\":1.49,\"recent_average_frustration_score\":6.8},\"most_frustrated_conversations\":[{\"conversation_id\":\"conversation_id\",\"agent_id\":\"agent_id\",\"start_time_unix_secs\":7,\"overall_label\":\"positive\",\"overall_sentiment_score\":6.24,\"overall_frustration_score\":0.96}]}],\"next_cursor\":\"next_cursor\",\"has_more\":false}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.GetConversationUsersPageResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.GetConversationUsersPageResponseModel did not round-trip."
        );
    }
}
