using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.DefaultSharingGroupResponseModel</c>.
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
public class DefaultSharingGroupResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"group\":{\"name\":\"name\",\"id\":\"id\",\"members\":[\"members\"],\"permissions\":[\"text_to_speech\"],\"group_usage_limit\":2,\"group_pvc_limit\":9,\"group_concurrency_limit\":4,\"group_dubbing_concurrency_limit\":10,\"group_music_concurrency_limit\":7,\"character_count\":0,\"is_scim_synced\":true,\"scim_group\":{\"scim_external_id\":\"scim_external_id\",\"display_name\":\"display_name\",\"created_at_unix\":8,\"updated_at_unix\":0,\"seat_type\":\"workspace_admin\"},\"scim_frozen\":false},\"permission_level\":\"admin\"}";

        var instance = TestJson.Deserialize<global::ElevenLabs.DefaultSharingGroupResponseModel>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.DefaultSharingGroupResponseModel did not round-trip."
        );
    }
}
