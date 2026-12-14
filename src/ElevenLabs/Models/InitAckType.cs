using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(InitAckType.InitAckTypeSerializer))]
[Serializable]
public readonly record struct InitAckType : IStringEnum
{
    public static readonly InitAckType InitAck = new(Values.InitAck);

    public InitAckType(string value)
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
    public static InitAckType FromCustom(string value)
    {
        return new InitAckType(value);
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

    public static bool operator ==(InitAckType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(InitAckType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(InitAckType value) => value.Value;

    public static explicit operator InitAckType(string value) => new(value);

    internal class InitAckTypeSerializer : JsonConverter<InitAckType>
    {
        public override InitAckType Read(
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
            return new InitAckType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            InitAckType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override InitAckType ReadAsPropertyName(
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
            return new InitAckType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            InitAckType value,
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
        public const string InitAck = "init_ack";
    }
}
