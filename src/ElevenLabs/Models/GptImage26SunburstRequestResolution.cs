using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The resolution of the output image.</summary>
[JsonConverter(
    typeof(GptImage26SunburstRequestResolution.GptImage26SunburstRequestResolutionSerializer)
)]
[Serializable]
public readonly record struct GptImage26SunburstRequestResolution : IStringEnum
{
    public static readonly GptImage26SunburstRequestResolution OneK = new(Values.OneK);

    public static readonly GptImage26SunburstRequestResolution TwoK = new(Values.TwoK);

    public static readonly GptImage26SunburstRequestResolution FourK = new(Values.FourK);

    public GptImage26SunburstRequestResolution(string value)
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
    public static GptImage26SunburstRequestResolution FromCustom(string value)
    {
        return new GptImage26SunburstRequestResolution(value);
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

    public static bool operator ==(GptImage26SunburstRequestResolution value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage26SunburstRequestResolution value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage26SunburstRequestResolution value) =>
        value.Value;

    public static explicit operator GptImage26SunburstRequestResolution(string value) => new(value);

    internal class GptImage26SunburstRequestResolutionSerializer
        : JsonConverter<GptImage26SunburstRequestResolution>
    {
        public override GptImage26SunburstRequestResolution Read(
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
            return new GptImage26SunburstRequestResolution(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage26SunburstRequestResolution value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage26SunburstRequestResolution ReadAsPropertyName(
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
            return new GptImage26SunburstRequestResolution(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage26SunburstRequestResolution value,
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
        public const string OneK = "1K";

        public const string TwoK = "2K";

        public const string FourK = "4K";
    }
}
