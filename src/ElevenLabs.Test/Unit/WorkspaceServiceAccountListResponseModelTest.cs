using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.WorkspaceServiceAccountListResponseModel</c>.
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
public class WorkspaceServiceAccountListResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"service-accounts\":[{\"service_account_user_id\":\"service_account_user_id\",\"name\":\"name\",\"created_at_unix\":4,\"api-keys\":[{\"name\":\"name\",\"hint\":\"hint\",\"key_id\":\"key_id\",\"service_account_user_id\":\"service_account_user_id\",\"created_at_unix\":5,\"is_disabled\":true,\"permissions\":[\"text_to_speech\"],\"disable_reason\":\"trial_ended\",\"character_limit\":1,\"character_count\":1,\"hashed_xi_api_key\":\"hashed_xi_api_key\",\"allowed_ips\":[\"allowed_ips\"],\"third_party_disable_allowed\":true,\"platform_limits\":{\"credits\":{\"limit\":7,\"usage\":8},\"pvc\":{\"limit\":3},\"concurrency\":{\"limit\":3},\"dubbing_concurrency\":{\"limit\":3},\"music_concurrency\":{\"limit\":3}},\"expires_at_unix\":6}],\"default_sharing_groups\":[{\"group\":{\"name\":\"name\",\"id\":\"id\",\"members\":[\"members\"],\"permissions\":[\"text_to_speech\"],\"group_usage_limit\":10,\"group_pvc_limit\":7,\"group_concurrency_limit\":0,\"group_dubbing_concurrency_limit\":9,\"group_music_concurrency_limit\":8,\"character_count\":0,\"is_scim_synced\":false,\"scim_group\":{\"scim_external_id\":\"scim_external_id\",\"display_name\":\"display_name\",\"created_at_unix\":1,\"updated_at_unix\":7,\"seat_type\":\"workspace_admin\"},\"scim_frozen\":true},\"permission_level\":\"admin\"}]}]}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.WorkspaceServiceAccountListResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.WorkspaceServiceAccountListResponseModel did not round-trip."
        );
    }
}
