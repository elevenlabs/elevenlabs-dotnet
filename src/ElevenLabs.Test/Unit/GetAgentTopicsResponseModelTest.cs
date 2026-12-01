using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.GetAgentTopicsResponseModel</c>.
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
public class GetAgentTopicsResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"topics\":[{\"topic_id\":\"topic_id\",\"label\":\"label\",\"description\":\"description\",\"conversation_count\":9,\"parent_topic_id\":\"parent_topic_id\",\"x_2d\":9.79,\"y_2d\":0.96,\"metrics\":{\"conversation_count\":2,\"sentiment\":{\"sentiment\":{\"count\":2,\"sum\":3.56,\"min\":6.47,\"max\":0.37},\"frustration\":{\"count\":2,\"sum\":3.56,\"min\":6.47,\"max\":0.37},\"positive_count\":8,\"neutral_count\":2,\"negative_count\":0},\"evaluation_criteria\":[{\"criteria_id\":\"criteria_id\",\"success_count\":5,\"failure_count\":7,\"unknown_count\":10}]},\"success_rate\":2.27}],\"window_start_unix_secs\":4,\"window_end_unix_secs\":5,\"aggregated_run_count\":5,\"has_more\":true,\"next_cursor\":\"next_cursor\"}";

        var instance = TestJson.Deserialize<global::ElevenLabs.GetAgentTopicsResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.GetAgentTopicsResponseModel did not round-trip."
        );
    }
}
