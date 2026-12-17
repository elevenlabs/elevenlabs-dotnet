using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.OTelTracePayload</c>.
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
public class OTelTracePayloadTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"resourceSpans\":[{\"resource\":{\"attributes\":[{\"key\":\"key\",\"value\":{\"key\":\"exercitation a\"}}]},\"scopeSpans\":[{\"scope\":{\"name\":\"name\",\"version\":\"version\"},\"spans\":[{\"traceId\":\"traceId\",\"spanId\":\"spanId\",\"parentSpanId\":\"parentSpanId\",\"name\":\"name\",\"kind\":2,\"startTimeUnixNano\":\"startTimeUnixNano\",\"endTimeUnixNano\":\"endTimeUnixNano\",\"attributes\":[{\"key\":\"key\",\"value\":{\"key\":\"exercitation a\"}}],\"status\":{\"code\":0,\"message\":\"message\"}}]}]}]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.OTelTracePayload>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.OTelTracePayload did not round-trip."
        );
    }
}
