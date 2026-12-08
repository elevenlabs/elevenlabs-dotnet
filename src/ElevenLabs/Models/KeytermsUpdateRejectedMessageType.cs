using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(KeytermsUpdateRejectedMessageType.KeytermsUpdateRejectedMessageTypeSerializer)
)]
[Serializable]
public readonly record struct KeytermsUpdateRejectedMessageType : IStringEnum
{
    public static readonly KeytermsUpdateRejectedMessageType KeytermsUpdateRejected = new(
        Values.KeytermsUpdateRejected
    );

    public KeytermsUpdateRejectedMessageType(string value)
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
    public static KeytermsUpdateRejectedMessageType FromCustom(string value)
    {
        return new KeytermsUpdateRejectedMessageType(value);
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

    public static bool operator ==(KeytermsUpdateRejectedMessageType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(KeytermsUpdateRejectedMessageType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(KeytermsUpdateRejectedMessageType value) => value.Value;

    public static explicit operator KeytermsUpdateRejectedMessageType(string value) => new(value);

    internal class KeytermsUpdateRejectedMessageTypeSerializer
        : JsonConverter<KeytermsUpdateRejectedMessageType>
    {
        public override KeytermsUpdateRejectedMessageType Read(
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
            return new KeytermsUpdateRejectedMessageType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            KeytermsUpdateRejectedMessageType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override KeytermsUpdateRejectedMessageType ReadAsPropertyName(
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
            return new KeytermsUpdateRejectedMessageType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            KeytermsUpdateRejectedMessageType value,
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
        public const string KeytermsUpdateRejected = "keyterms_update_rejected";
    }
}
