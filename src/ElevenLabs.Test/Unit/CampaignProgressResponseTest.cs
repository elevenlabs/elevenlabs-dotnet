using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.CampaignProgressResponse</c>.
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
public class CampaignProgressResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"leads\":{\"total\":3,\"uncalled\":7,\"leads_needing_attention\":1,\"active\":7,\"finished\":2,\"finished_by_disposition\":{\"key\":2}},\"conversations\":{\"scheduled\":6,\"scheduled_by_type\":{\"key\":0},\"awaiting_permission\":5,\"in_progress\":6,\"awaiting_analysis\":10},\"next_call_time_unix\":5}";

        var instance = TestJson.Deserialize<global::ElevenLabs.CampaignProgressResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.CampaignProgressResponse did not round-trip."
        );
    }
}
