using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.FeaturesUsageCommonModel</c>.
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
public class FeaturesUsageCommonModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"language_detection\":{\"enabled\":false,\"used\":true},\"transfer_to_agent\":{\"enabled\":false,\"used\":true},\"transfer_to_number\":{\"enabled\":false,\"used\":true},\"multivoice\":{\"enabled\":false,\"used\":true},\"dtmf_tones\":{\"enabled\":false,\"used\":true},\"external_mcp_servers\":{\"enabled\":false,\"used\":true},\"pii_zrm_workspace\":true,\"pii_zrm_agent\":true,\"tool_dynamic_variable_updates\":{\"enabled\":false,\"used\":true},\"is_livekit\":false,\"voicemail_detection\":{\"enabled\":false,\"used\":true},\"dtmf_input\":{\"enabled\":false,\"used\":true},\"workflow\":{\"enabled\":true,\"tool_node\":{\"enabled\":false,\"used\":true},\"standalone_agent_node\":{\"enabled\":false,\"used\":true},\"phone_number_node\":{\"enabled\":false,\"used\":true},\"end_node\":{\"enabled\":false,\"used\":true},\"override_agent_node\":{\"enabled\":false,\"used\":true}},\"agent_testing\":{\"enabled\":true,\"tests_ran_after_last_modification\":true,\"tests_ran_in_last_7_days\":true},\"versioning\":{\"enabled\":false,\"used\":true},\"file_input\":{\"enabled\":false,\"used\":true},\"freeform_procedure\":{\"enabled\":false,\"used\":true},\"structured_procedure\":{\"enabled\":false,\"used\":true}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.FeaturesUsageCommonModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.FeaturesUsageCommonModel did not round-trip."
        );
    }
}
