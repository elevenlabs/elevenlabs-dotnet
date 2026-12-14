using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.AgentConfigOverrideConfig</c>.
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
public class AgentConfigOverrideConfigTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"first_message\":false,\"language\":true,\"max_conversation_duration_message\":true,\"prompt\":{\"prompt\":false,\"llm\":false,\"reasoning_effort\":false,\"tool_ids\":false,\"tool_ids_strict\":true,\"native_mcp_server_ids\":false,\"knowledge_base\":false}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.AgentConfigOverrideConfig>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.AgentConfigOverrideConfig did not round-trip."
        );
    }
}
