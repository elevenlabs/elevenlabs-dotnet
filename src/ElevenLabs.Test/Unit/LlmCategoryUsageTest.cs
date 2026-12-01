using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.LlmCategoryUsage</c>.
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
public class LlmCategoryUsageTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"irreversible_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":3,\"price\":8.43},\"input_cache_read\":{\"tokens\":3,\"price\":8.43},\"input_cache_write\":{\"tokens\":3,\"price\":8.43},\"output_total\":{\"tokens\":3,\"price\":8.43},\"output_total_reasoning_portion\":{\"tokens\":3,\"price\":8.43}}}},\"initiated_generation\":{\"model_usage\":{\"key\":{\"input\":{\"tokens\":3,\"price\":8.43},\"input_cache_read\":{\"tokens\":3,\"price\":8.43},\"input_cache_write\":{\"tokens\":3,\"price\":8.43},\"output_total\":{\"tokens\":3,\"price\":8.43},\"output_total_reasoning_portion\":{\"tokens\":3,\"price\":8.43}}}}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.LlmCategoryUsage>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.LlmCategoryUsage did not round-trip."
        );
    }
}
