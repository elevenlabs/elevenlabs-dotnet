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
            "{\"concurrency\":6,\"convai_concurrency\":4,\"enterprise_music_concurrency\":8,\"music_finetunes_total_limit\":0,\"music_finetunes_monthly_limit\":3,\"music_finetunes_concurrency_limit\":7,\"convai_chars_per_minute\":5,\"convai_asr_chars_per_minute\":8,\"force_logging_disabled\":false,\"can_request_manual_pro_voice_verification\":false,\"can_bypass_voice_captcha\":false,\"moderation\":{\"is_in_probation\":true,\"enterprise_check_nogo_voice\":false,\"enterprise_check_block_nogo_voice\":true,\"never_live_moderate\":true,\"nogo_voice_similar_voice_upload_count\":4,\"enterprise_background_moderation_enabled\":false,\"is_ivc_captcha_required\":true,\"safety_status\":\"appeal_approved\",\"warning_status\":\"warning\",\"on_watchlist\":false},\"unused_characters_rolled_over_from_previous_period\":9,\"overused_characters_rolled_over_from_previous_period\":7,\"usage\":{\"rollover_credits_quota\":6,\"subscription_cycle_credits_quota\":9,\"manually_gifted_credits_quota\":3,\"payg_credits_quota\":3,\"rollover_credits_used\":6,\"subscription_cycle_credits_used\":6,\"manually_gifted_credits_used\":10,\"payg_credits_used\":0,\"paid_usage_based_credits_used\":1,\"actual_reported_credits\":0}}";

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
