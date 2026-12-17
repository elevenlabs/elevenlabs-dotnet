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
            "{\"service-accounts\":[{\"service_account_user_id\":\"service_account_user_id\",\"name\":\"name\",\"created_at_unix\":7,\"api-keys\":[{\"name\":\"name\",\"hint\":\"hint\",\"key_id\":\"key_id\",\"service_account_user_id\":\"service_account_user_id\",\"created_at_unix\":7,\"is_disabled\":true,\"permissions\":[\"text_to_speech\"],\"disable_reason\":\"trial_ended\",\"character_limit\":8,\"character_count\":1,\"hashed_xi_api_key\":\"hashed_xi_api_key\",\"allowed_ips\":[\"allowed_ips\"],\"third_party_disable_allowed\":false,\"platform_limits\":{\"credits\":{\"limit\":10,\"usage\":9},\"pvc\":{\"limit\":5},\"concurrency\":{\"limit\":5},\"dubbing_concurrency\":{\"limit\":5},\"music_concurrency\":{\"limit\":5}},\"expires_at_unix\":1}],\"default_sharing_groups\":[{\"group\":{\"name\":\"name\",\"id\":\"id\",\"members\":[\"members\"],\"permissions\":[\"text_to_speech\"],\"group_usage_limit\":10,\"group_pvc_limit\":0,\"group_concurrency_limit\":1,\"group_dubbing_concurrency_limit\":10,\"group_music_concurrency_limit\":5,\"character_count\":9,\"is_scim_synced\":false,\"scim_group\":{\"scim_external_id\":\"scim_external_id\",\"display_name\":\"display_name\",\"created_at_unix\":4,\"updated_at_unix\":9,\"seat_type\":\"workspace_admin\"},\"scim_frozen\":true},\"permission_level\":\"admin\"}]}]}";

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
