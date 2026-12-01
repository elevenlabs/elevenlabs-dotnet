using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.AgentSummaryBatchSuccessfulResponseModel</c>.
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
public class AgentSummaryBatchSuccessfulResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"status\":\"success\",\"data\":{\"agent_id\":\"agent_id\",\"name\":\"name\",\"voice_id\":\"voice_id\",\"tags\":[\"tags\"],\"created_at_unix_secs\":8,\"updated_at_unix_secs\":5,\"access_info\":{\"is_creator\":false,\"creator_name\":\"creator_name\",\"creator_email\":\"creator_email\",\"role\":\"admin\",\"anonymous_access_level_override\":\"admin\",\"access_source\":\"creator\"},\"last_call_time_unix_secs\":2,\"archived\":false}}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.AgentSummaryBatchSuccessfulResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.AgentSummaryBatchSuccessfulResponseModel did not round-trip."
        );
    }
}
