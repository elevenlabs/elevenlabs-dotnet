using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.ResellerWorkspaceUsage</c>.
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
public class ResellerWorkspaceUsageTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"channels\":[{\"channel\":\"phone\",\"quantity\":9.56}],\"llm_tokens\":[{\"charge_type\":\"llm_input_tokens\",\"model\":\"gpt-4o-mini\",\"quantity\":2.87}],\"workspace_id\":\"workspace_id\",\"business_name\":\"business_name\",\"metadata\":{\"key\":\"metadata\"},\"phone_numbers\":[\"phone_numbers\"],\"receptionists\":[{\"channels\":[{\"channel\":\"phone\",\"quantity\":9.56}],\"llm_tokens\":[{\"charge_type\":\"llm_input_tokens\",\"model\":\"gpt-4o-mini\",\"quantity\":2.87}],\"agent_id\":\"agent_id\"}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.ResellerWorkspaceUsage>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.ResellerWorkspaceUsage did not round-trip."
        );
    }
}
