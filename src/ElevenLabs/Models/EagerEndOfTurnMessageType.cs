using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(EagerEndOfTurnMessageType.EagerEndOfTurnMessageTypeSerializer))]
[Serializable]
public readonly record struct EagerEndOfTurnMessageType : IStringEnum
{
    public static readonly EagerEndOfTurnMessageType EagerEndOfTurn = new(Values.EagerEndOfTurn);

    public EagerEndOfTurnMessageType(string value)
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
    public static EagerEndOfTurnMessageType FromCustom(string value)
    {
        return new EagerEndOfTurnMessageType(value);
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

    public static bool operator ==(EagerEndOfTurnMessageType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EagerEndOfTurnMessageType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EagerEndOfTurnMessageType value) => value.Value;

    public static explicit operator EagerEndOfTurnMessageType(string value) => new(value);

    internal class EagerEndOfTurnMessageTypeSerializer : JsonConverter<EagerEndOfTurnMessageType>
    {
        public override EagerEndOfTurnMessageType Read(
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
            return new EagerEndOfTurnMessageType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EagerEndOfTurnMessageType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EagerEndOfTurnMessageType ReadAsPropertyName(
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
            return new EagerEndOfTurnMessageType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EagerEndOfTurnMessageType value,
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
        public const string EagerEndOfTurn = "eager_end_of_turn";
    }
}
