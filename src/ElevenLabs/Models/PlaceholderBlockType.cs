using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(PlaceholderBlockType.PlaceholderBlockTypeSerializer))]
[Serializable]
public readonly record struct PlaceholderBlockType : IStringEnum
{
    public static readonly PlaceholderBlockType Placeholder = new(Values.Placeholder);

    public PlaceholderBlockType(string value)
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
    public static PlaceholderBlockType FromCustom(string value)
    {
        return new PlaceholderBlockType(value);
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

    public static bool operator ==(PlaceholderBlockType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PlaceholderBlockType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PlaceholderBlockType value) => value.Value;

    public static explicit operator PlaceholderBlockType(string value) => new(value);

    internal class PlaceholderBlockTypeSerializer : JsonConverter<PlaceholderBlockType>
    {
        public override PlaceholderBlockType Read(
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
            return new PlaceholderBlockType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PlaceholderBlockType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PlaceholderBlockType ReadAsPropertyName(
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
            return new PlaceholderBlockType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PlaceholderBlockType value,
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
        public const string Placeholder = "placeholder";
    }
}
