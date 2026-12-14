using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.InvoiceResponse</c>.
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
public class InvoiceResponseTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"amount_due_cents\":7,\"subtotal_cents\":10,\"tax_cents\":0,\"discount_percent_off\":3.99,\"discount_amount_off\":6.15,\"discounts\":[{\"discount_percent_off\":1.51,\"discount_amount_off\":0.83}],\"next_payment_attempt_unix\":5,\"payment_intent_status\":\"canceled\",\"payment_intent_statusses\":[\"canceled\"]}";

        var instance = TestJson.Deserialize<global::ElevenLabs.InvoiceResponse>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.InvoiceResponse did not round-trip."
        );
    }
}
