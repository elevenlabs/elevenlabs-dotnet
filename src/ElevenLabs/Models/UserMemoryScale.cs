using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>How much of a user's history an agent carries into the prompt.</summary>
[JsonConverter(typeof(UserMemoryScale.UserMemoryScaleSerializer))]
[Serializable]
public readonly record struct UserMemoryScale : IStringEnum
{
    public static readonly UserMemoryScale Minimal = new(Values.Minimal);

    public static readonly UserMemoryScale Balanced = new(Values.Balanced);

    public static readonly UserMemoryScale Maximum = new(Values.Maximum);

    public UserMemoryScale(string value)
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
    public static UserMemoryScale FromCustom(string value)
    {
        return new UserMemoryScale(value);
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

    public static bool operator ==(UserMemoryScale value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UserMemoryScale value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UserMemoryScale value) => value.Value;

    public static explicit operator UserMemoryScale(string value) => new(value);

    internal class UserMemoryScaleSerializer : JsonConverter<UserMemoryScale>
    {
        public override UserMemoryScale Read(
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
            return new UserMemoryScale(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UserMemoryScale value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UserMemoryScale ReadAsPropertyName(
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
            return new UserMemoryScale(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UserMemoryScale value,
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
        public const string Minimal = "minimal";

        public const string Balanced = "balanced";

        public const string Maximum = "maximum";
    }
}
