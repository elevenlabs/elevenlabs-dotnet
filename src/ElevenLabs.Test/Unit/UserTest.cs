using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.User</c>.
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
public class UserTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"user_id\":\"user_id\",\"workspace_id\":\"workspace_id\",\"subscription\":{\"tier\":\"tier\",\"character_count\":9,\"character_limit\":8,\"max_character_limit_extension\":1,\"max_credit_limit_extension\":3,\"can_extend_character_limit\":false,\"allowed_to_extend_character_limit\":true,\"next_character_count_reset_unix\":0,\"voice_slots_used\":5,\"professional_voice_slots_used\":0,\"professional_voice_slots_used_in_workspace\":5,\"voice_limit\":1,\"max_voice_add_edits\":7,\"voice_add_edit_counter\":3,\"professional_voice_limit\":0,\"can_extend_voice_limit\":false,\"can_use_instant_voice_cloning\":false,\"can_use_professional_voice_cloning\":true,\"currency\":\"usd\",\"current_overage\":{\"amount\":\"-005953632\",\"currency\":\"usd\"},\"status\":\"trialing\",\"billing_period\":\"monthly_period\",\"character_refresh_period\":\"monthly_period\"},\"is_new_user\":false,\"can_use_delayed_payment_methods\":true,\"is_onboarding_completed\":true,\"is_onboarding_checklist_completed\":true,\"show_compliance_terms\":true,\"first_name\":\"first_name\",\"email\":\"email\",\"picture\":\"picture\",\"is_api_key_hashed\":true,\"xi_api_key_preview\":\"xi_api_key_preview\",\"referral_link_code\":\"referral_link_code\",\"partnerstack_partner_default_link\":\"partnerstack_partner_default_link\",\"created_at\":6,\"seat_type\":\"workspace_admin\"}";

        var instance = TestJson.Deserialize<global::ElevenLabs.User>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(wire, serialized, "global::ElevenLabs.User did not round-trip.");
    }
}
