using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Why a period ended. Stripe values map from ``invoice.billing_reason``.</summary>
[JsonConverter(typeof(ReceptionGrantReason.ReceptionGrantReasonSerializer))]
[Serializable]
public readonly record struct ReceptionGrantReason : IStringEnum
{
    public static readonly ReceptionGrantReason NewSubscription = new(Values.NewSubscription);

    public static readonly ReceptionGrantReason Renewal = new(Values.Renewal);

    public static readonly ReceptionGrantReason TierChange = new(Values.TierChange);

    public static readonly ReceptionGrantReason AnnualRefresh = new(Values.AnnualRefresh);

    public static readonly ReceptionGrantReason Trial = new(Values.Trial);

    public static readonly ReceptionGrantReason Admin = new(Values.Admin);

    public static readonly ReceptionGrantReason SubscriptionEnded = new(Values.SubscriptionEnded);

    public ReceptionGrantReason(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static ReceptionGrantReason FromCustom(string value)
    {
        return new ReceptionGrantReason(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(ReceptionGrantReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionGrantReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionGrantReason value) => value.Value;

    public static explicit operator ReceptionGrantReason(string value) => new(value);

    internal class ReceptionGrantReasonSerializer : JsonConverter<ReceptionGrantReason>
    {
        public override ReceptionGrantReason Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new ReceptionGrantReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionGrantReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionGrantReason ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new ReceptionGrantReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionGrantReason value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string NewSubscription = "new_subscription";

        public const string Renewal = "renewal";

        public const string TierChange = "tier_change";

        public const string AnnualRefresh = "annual_refresh";

        public const string Trial = "trial";

        public const string Admin = "admin";

        public const string SubscriptionEnded = "subscription_ended";
    }
}
