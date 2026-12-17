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
            "{\"concurrency\":2,\"convai_concurrency\":2,\"enterprise_music_concurrency\":1,\"music_finetunes_total_limit\":6,\"music_finetunes_monthly_limit\":10,\"music_finetunes_concurrency_limit\":10,\"convai_chars_per_minute\":6,\"convai_asr_chars_per_minute\":10,\"force_logging_disabled\":false,\"can_request_manual_pro_voice_verification\":false,\"can_bypass_voice_captcha\":true,\"moderation\":{\"is_in_probation\":true,\"enterprise_check_nogo_voice\":false,\"enterprise_check_block_nogo_voice\":true,\"never_live_moderate\":false,\"nogo_voice_similar_voice_upload_count\":4,\"enterprise_background_moderation_enabled\":false,\"is_ivc_captcha_required\":false,\"safety_status\":\"appeal_approved\",\"warning_status\":\"warning\",\"on_watchlist\":false},\"unused_characters_rolled_over_from_previous_period\":5,\"overused_characters_rolled_over_from_previous_period\":7,\"usage\":{\"rollover_credits_quota\":10,\"subscription_cycle_credits_quota\":7,\"manually_gifted_credits_quota\":0,\"payg_credits_quota\":8,\"rollover_credits_used\":5,\"subscription_cycle_credits_used\":3,\"manually_gifted_credits_used\":9,\"payg_credits_used\":6,\"paid_usage_based_credits_used\":5,\"actual_reported_credits\":10}}";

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
