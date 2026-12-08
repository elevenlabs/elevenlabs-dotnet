using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(MarkActivityReadParamsSmbToolType.MarkActivityReadParamsSmbToolTypeSerializer)
)]
[Serializable]
public readonly record struct MarkActivityReadParamsSmbToolType : IStringEnum
{
    public static readonly MarkActivityReadParamsSmbToolType MarkActivityRead = new(
        Values.MarkActivityRead
    );

    public MarkActivityReadParamsSmbToolType(string value)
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
    public static MarkActivityReadParamsSmbToolType FromCustom(string value)
    {
        return new MarkActivityReadParamsSmbToolType(value);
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

    public static bool operator ==(MarkActivityReadParamsSmbToolType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MarkActivityReadParamsSmbToolType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MarkActivityReadParamsSmbToolType value) => value.Value;

    public static explicit operator MarkActivityReadParamsSmbToolType(string value) => new(value);

    internal class MarkActivityReadParamsSmbToolTypeSerializer
        : JsonConverter<MarkActivityReadParamsSmbToolType>
    {
        public override MarkActivityReadParamsSmbToolType Read(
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
            return new MarkActivityReadParamsSmbToolType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MarkActivityReadParamsSmbToolType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MarkActivityReadParamsSmbToolType ReadAsPropertyName(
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
            return new MarkActivityReadParamsSmbToolType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MarkActivityReadParamsSmbToolType value,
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
        public const string MarkActivityRead = "mark_activity_read";
    }
}
