using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The background of the output image. With `auto`, the model picks the background that suits the image.</summary>
[JsonConverter(
    typeof(GptImage25SunburstRequestBackground.GptImage25SunburstRequestBackgroundSerializer)
)]
[Serializable]
public readonly record struct GptImage25SunburstRequestBackground : IStringEnum
{
    public static readonly GptImage25SunburstRequestBackground Transparent = new(
        Values.Transparent
    );

    public static readonly GptImage25SunburstRequestBackground Opaque = new(Values.Opaque);

    public static readonly GptImage25SunburstRequestBackground Auto = new(Values.Auto);

    public GptImage25SunburstRequestBackground(string value)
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
    public static GptImage25SunburstRequestBackground FromCustom(string value)
    {
        return new GptImage25SunburstRequestBackground(value);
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

    public static bool operator ==(GptImage25SunburstRequestBackground value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage25SunburstRequestBackground value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage25SunburstRequestBackground value) =>
        value.Value;

    public static explicit operator GptImage25SunburstRequestBackground(string value) => new(value);

    internal class GptImage25SunburstRequestBackgroundSerializer
        : JsonConverter<GptImage25SunburstRequestBackground>
    {
        public override GptImage25SunburstRequestBackground Read(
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
            return new GptImage25SunburstRequestBackground(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage25SunburstRequestBackground value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage25SunburstRequestBackground ReadAsPropertyName(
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
            return new GptImage25SunburstRequestBackground(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage25SunburstRequestBackground value,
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
        public const string Transparent = "transparent";

        public const string Opaque = "opaque";

        public const string Auto = "auto";
    }
}
