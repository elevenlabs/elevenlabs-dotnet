using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.SubscriptionExtrasResponseModel</c>.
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
public class SubscriptionExtrasResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"concurrency\":2,\"convai_concurrency\":5,\"enterprise_music_concurrency\":6,\"music_finetunes_total_limit\":9,\"music_finetunes_monthly_limit\":5,\"music_finetunes_concurrency_limit\":4,\"convai_chars_per_minute\":0,\"convai_asr_chars_per_minute\":1,\"force_logging_disabled\":false,\"can_request_manual_pro_voice_verification\":true,\"can_bypass_voice_captcha\":true,\"moderation\":{\"is_in_probation\":true,\"enterprise_check_nogo_voice\":true,\"enterprise_check_block_nogo_voice\":true,\"never_live_moderate\":false,\"nogo_voice_similar_voice_upload_count\":7,\"enterprise_background_moderation_enabled\":true,\"is_ivc_captcha_required\":false,\"safety_status\":\"appeal_approved\",\"warning_status\":\"warning\",\"on_watchlist\":true},\"unused_characters_rolled_over_from_previous_period\":3,\"overused_characters_rolled_over_from_previous_period\":1,\"usage\":{\"rollover_credits_quota\":3,\"subscription_cycle_credits_quota\":7,\"manually_gifted_credits_quota\":5,\"payg_credits_quota\":4,\"rollover_credits_used\":2,\"subscription_cycle_credits_used\":8,\"manually_gifted_credits_used\":8,\"payg_credits_used\":2,\"paid_usage_based_credits_used\":2,\"actual_reported_credits\":2}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.SubscriptionExtrasResponseModel>(
            wire
        );
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.SubscriptionExtrasResponseModel did not round-trip."
        );
    }
}
