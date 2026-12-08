using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The background of the output image. With `auto`, the model picks the background that suits the image.</summary>
[JsonConverter(typeof(GptImage26FlareRequestBackground.GptImage26FlareRequestBackgroundSerializer))]
[Serializable]
public readonly record struct GptImage26FlareRequestBackground : IStringEnum
{
    public static readonly GptImage26FlareRequestBackground Transparent = new(Values.Transparent);

    public static readonly GptImage26FlareRequestBackground Opaque = new(Values.Opaque);

    public static readonly GptImage26FlareRequestBackground Auto = new(Values.Auto);

    public GptImage26FlareRequestBackground(string value)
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
    public static GptImage26FlareRequestBackground FromCustom(string value)
    {
        return new GptImage26FlareRequestBackground(value);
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

    public static bool operator ==(GptImage26FlareRequestBackground value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage26FlareRequestBackground value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage26FlareRequestBackground value) => value.Value;

    public static explicit operator GptImage26FlareRequestBackground(string value) => new(value);

    internal class GptImage26FlareRequestBackgroundSerializer
        : JsonConverter<GptImage26FlareRequestBackground>
    {
        public override GptImage26FlareRequestBackground Read(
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
            return new GptImage26FlareRequestBackground(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage26FlareRequestBackground value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage26FlareRequestBackground ReadAsPropertyName(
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
            return new GptImage26FlareRequestBackground(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage26FlareRequestBackground value,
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
