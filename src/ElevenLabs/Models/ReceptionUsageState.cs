using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Where a conversation's usage last stood against its allowance.</summary>
[JsonConverter(typeof(ReceptionUsageState.ReceptionUsageStateSerializer))]
[Serializable]
public readonly record struct ReceptionUsageState : IStringEnum
{
    public static readonly ReceptionUsageState WithinAllowance = new(Values.WithinAllowance);

    public static readonly ReceptionUsageState Overage = new(Values.Overage);

    public static readonly ReceptionUsageState Stopped = new(Values.Stopped);

    public ReceptionUsageState(string value)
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
    public static ReceptionUsageState FromCustom(string value)
    {
        return new ReceptionUsageState(value);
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

    public static bool operator ==(ReceptionUsageState value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionUsageState value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionUsageState value) => value.Value;

    public static explicit operator ReceptionUsageState(string value) => new(value);

    internal class ReceptionUsageStateSerializer : JsonConverter<ReceptionUsageState>
    {
        public override ReceptionUsageState Read(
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
            return new ReceptionUsageState(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionUsageState value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionUsageState ReadAsPropertyName(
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
            return new ReceptionUsageState(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionUsageState value,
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
        public const string WithinAllowance = "within_allowance";

        public const string Overage = "overage";

        public const string Stopped = "stopped";
    }
}
