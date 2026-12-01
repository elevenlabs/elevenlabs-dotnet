using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The background of the output image. With `auto`, the model picks the background that suits the image.</summary>
[JsonConverter(typeof(GptImage25FlareRequestBackground.GptImage25FlareRequestBackgroundSerializer))]
[Serializable]
public readonly record struct GptImage25FlareRequestBackground : IStringEnum
{
    public static readonly GptImage25FlareRequestBackground Transparent = new(Values.Transparent);

    public static readonly GptImage25FlareRequestBackground Opaque = new(Values.Opaque);

    public static readonly GptImage25FlareRequestBackground Auto = new(Values.Auto);

    public GptImage25FlareRequestBackground(string value)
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
    public static GptImage25FlareRequestBackground FromCustom(string value)
    {
        return new GptImage25FlareRequestBackground(value);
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

    public static bool operator ==(GptImage25FlareRequestBackground value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage25FlareRequestBackground value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage25FlareRequestBackground value) => value.Value;

    public static explicit operator GptImage25FlareRequestBackground(string value) => new(value);

    internal class GptImage25FlareRequestBackgroundSerializer
        : JsonConverter<GptImage25FlareRequestBackground>
    {
        public override GptImage25FlareRequestBackground Read(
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
            return new GptImage25FlareRequestBackground(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage25FlareRequestBackground value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage25FlareRequestBackground ReadAsPropertyName(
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
            return new GptImage25FlareRequestBackground(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage25FlareRequestBackground value,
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
