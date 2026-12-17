using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ReceptionCustomerFacingAgentResponse</c>.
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
public class ReceptionCustomerFacingAgentResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"agent_id\":\"agent_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"config\":{\"additional_instructions\":\"laborum Duis\",\"tone_traits\":[\"esse laboris\"],\"details_to_collect\":[\"magna non\"],\"llm\":\"gpt-4o-mini\",\"reasoning_effort\":\"none\",\"disable_rag\":true,\"background_voice_detection\":true,\"turn_eagerness\":\"patient\",\"voice_id\":\"21m00Tcm4TlvDq8ikWAM\",\"language\":\"eiusmod\",\"additional_languages\":[\"sunt dolo\"],\"first_message\":\"Hi, thanks for calling Bloom Salon! How can I help you today?\",\"first_message_mode\":\"interruptible\",\"enable_end_call_tool\":true,\"enable_skip_turn_tool\":true,\"enable_play_keypad_touch_tone_tool\":true,\"agent_rules\":[{\"title\":\"enim sunt cu\",\"description\":\"minim vo\",\"priority\":\"strict\",\"id\":\"rule_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"created_at_unix\":6,\"updated_at_unix\":6}],\"transfer_rules\":[{\"label\":\"ex culpa Lorem\",\"phone_number\":\"mollit\",\"condition\":\"exercitat\",\"post_dial_digits\":\"7\",\"id\":\"transferrule_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"created_at_unix\":7,\"updated_at_unix\":0}],\"hide_caller_number_on_transfers\":true,\"record_after_transfers\":false,\"procedures\":[{\"name\":\"occaecat offic\",\"trigger\":\"quisamet magna \",\"body\":\"1. Ask for the caller's name and order number.\\n2. Look up the order and read back its status.\",\"id\":\"agtprc_4801jx8k3m5n7p9q2r4s6t8v0w2y\",\"created_at_unix\":7,\"updated_at_unix\":1,\"source_key\":\"source_key\"}],\"enable_secure_mode\":true,\"enable_spam_protection\":true},\"deactivated_at_unix\":7,\"deactivation_reason\":\"tier_downgrade\",\"name\":\"Front Desk\",\"agent_exists\":true,\"is_transfer_allowed\":true,\"widget\":{\"orb_color_1\":\"#2792dc\",\"orb_color_2\":\"#9ce6e6\",\"variant\":\"tiny\",\"placement\":\"top-left\",\"dismissible\":false,\"main_label\":\"main_label\",\"start_call\":\"start_call\"}}";

        var instance =
            TestJson.Deserialize<global::ElevenLabs.ReceptionCustomerFacingAgentResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ReceptionCustomerFacingAgentResponse did not round-trip."
        );
    }
}
