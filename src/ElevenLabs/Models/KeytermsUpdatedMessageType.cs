using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(KeytermsUpdatedMessageType.KeytermsUpdatedMessageTypeSerializer))]
[Serializable]
public readonly record struct KeytermsUpdatedMessageType : IStringEnum
{
    public static readonly KeytermsUpdatedMessageType KeytermsUpdated = new(Values.KeytermsUpdated);

    public KeytermsUpdatedMessageType(string value)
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
    public static KeytermsUpdatedMessageType FromCustom(string value)
    {
        return new KeytermsUpdatedMessageType(value);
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

    public static bool operator ==(KeytermsUpdatedMessageType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(KeytermsUpdatedMessageType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(KeytermsUpdatedMessageType value) => value.Value;

    public static explicit operator KeytermsUpdatedMessageType(string value) => new(value);

    internal class KeytermsUpdatedMessageTypeSerializer : JsonConverter<KeytermsUpdatedMessageType>
    {
        public override KeytermsUpdatedMessageType Read(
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
            return new KeytermsUpdatedMessageType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            KeytermsUpdatedMessageType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override KeytermsUpdatedMessageType ReadAsPropertyName(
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
            return new KeytermsUpdatedMessageType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            KeytermsUpdatedMessageType value,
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
        public const string KeytermsUpdated = "keyterms_updated";
    }
}
