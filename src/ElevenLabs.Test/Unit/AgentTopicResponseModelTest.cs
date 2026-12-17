using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.AgentTopicResponseModel</c>.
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
public class AgentTopicResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"topic_id\":\"topic_id\",\"label\":\"label\",\"description\":\"description\",\"conversation_count\":9,\"parent_topic_id\":\"parent_topic_id\",\"x_2d\":0.29,\"y_2d\":5.48,\"metrics\":{\"conversation_count\":5,\"sentiment\":{\"sentiment\":{\"count\":3,\"sum\":2.44,\"min\":1.77,\"max\":3.1},\"frustration\":{\"count\":3,\"sum\":2.44,\"min\":1.77,\"max\":3.1},\"positive_count\":6,\"neutral_count\":3,\"negative_count\":7},\"evaluation_criteria\":[{\"criteria_id\":\"criteria_id\",\"success_count\":4,\"failure_count\":1,\"unknown_count\":4}]},\"success_rate\":5.61}";

        var instance = TestJson.Deserialize<global::ElevenLabs.AgentTopicResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.AgentTopicResponseModel did not round-trip."
        );
    }
}
