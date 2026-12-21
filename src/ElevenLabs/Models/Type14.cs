using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(Type14.Type14Serializer))]
[Serializable]
public readonly record struct Type14 : IStringEnum
{
    public static readonly Type14 Boolean = new(Values.Boolean);

    public static readonly Type14 String = new(Values.String);

    public static readonly Type14 Integer = new(Values.Integer);

    public static readonly Type14 Number = new(Values.Number);

    public Type14(string value)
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
    public static Type14 FromCustom(string value)
    {
        return new Type14(value);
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

    public static bool operator ==(Type14 value1, string value2) => value1.Value.Equals(value2);

    public static bool operator !=(Type14 value1, string value2) => !value1.Value.Equals(value2);

    public static explicit operator string(Type14 value) => value.Value;

    public static explicit operator Type14(string value) => new(value);

    internal class Type14Serializer : JsonConverter<Type14>
    {
        public override Type14 Read(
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
            return new Type14(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            Type14 value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override Type14 ReadAsPropertyName(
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
            return new Type14(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            Type14 value,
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
        public const string Boolean = "boolean";

        public const string String = "string";

        public const string Integer = "integer";

        public const string Number = "number";
    }
}
