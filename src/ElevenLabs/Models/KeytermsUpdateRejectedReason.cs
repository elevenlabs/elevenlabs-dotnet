using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(KeytermsUpdateRejectedReason.KeytermsUpdateRejectedReasonSerializer))]
[Serializable]
public readonly record struct KeytermsUpdateRejectedReason : IStringEnum
{
    public static readonly KeytermsUpdateRejectedReason TooManyTerms = new(Values.TooManyTerms);

    public static readonly KeytermsUpdateRejectedReason TooManyCharacters = new(
        Values.TooManyCharacters
    );

    public static readonly KeytermsUpdateRejectedReason InvalidKeyterm = new(Values.InvalidKeyterm);

    public KeytermsUpdateRejectedReason(string value)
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
    public static KeytermsUpdateRejectedReason FromCustom(string value)
    {
        return new KeytermsUpdateRejectedReason(value);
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

    public static bool operator ==(KeytermsUpdateRejectedReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(KeytermsUpdateRejectedReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(KeytermsUpdateRejectedReason value) => value.Value;

    public static explicit operator KeytermsUpdateRejectedReason(string value) => new(value);

    internal class KeytermsUpdateRejectedReasonSerializer
        : JsonConverter<KeytermsUpdateRejectedReason>
    {
        public override KeytermsUpdateRejectedReason Read(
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
            return new KeytermsUpdateRejectedReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            KeytermsUpdateRejectedReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override KeytermsUpdateRejectedReason ReadAsPropertyName(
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
            return new KeytermsUpdateRejectedReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            KeytermsUpdateRejectedReason value,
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
        public const string TooManyTerms = "too_many_terms";

        public const string TooManyCharacters = "too_many_characters";

        public const string InvalidKeyterm = "invalid_keyterm";
    }
}
