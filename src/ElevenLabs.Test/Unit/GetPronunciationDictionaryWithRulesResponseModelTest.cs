using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.GetPronunciationDictionaryWithRulesResponseModel</c>.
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
public class GetPronunciationDictionaryWithRulesResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"id\":\"id\",\"latest_version_id\":\"latest_version_id\",\"latest_version_rules_num\":5,\"name\":\"name\",\"permission_on_resource\":\"admin\",\"created_by\":\"created_by\",\"creation_time_unix\":10,\"archived_time_unix\":6,\"description\":\"description\",\"rules\":[{\"string_to_replace\":\"string_to_replace\",\"case_sensitive\":true,\"word_boundaries\":true,\"type\":\"alias\",\"alias\":\"alias\"}]}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.GetPronunciationDictionaryWithRulesResponseModel>(
                wire
            );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.GetPronunciationDictionaryWithRulesResponseModel did not round-trip."
        );
    }
}
