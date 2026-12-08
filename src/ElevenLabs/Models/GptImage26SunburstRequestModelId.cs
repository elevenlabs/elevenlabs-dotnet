using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The model to use for the generation.</summary>
[JsonConverter(typeof(GptImage26SunburstRequestModelId.GptImage26SunburstRequestModelIdSerializer))]
[Serializable]
public readonly record struct GptImage26SunburstRequestModelId : IStringEnum
{
    public static readonly GptImage26SunburstRequestModelId GptImage26Sunburst = new(
        Values.GptImage26Sunburst
    );

    public GptImage26SunburstRequestModelId(string value)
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
    public static GptImage26SunburstRequestModelId FromCustom(string value)
    {
        return new GptImage26SunburstRequestModelId(value);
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

    public static bool operator ==(GptImage26SunburstRequestModelId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage26SunburstRequestModelId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage26SunburstRequestModelId value) => value.Value;

    public static explicit operator GptImage26SunburstRequestModelId(string value) => new(value);

    internal class GptImage26SunburstRequestModelIdSerializer
        : JsonConverter<GptImage26SunburstRequestModelId>
    {
        public override GptImage26SunburstRequestModelId Read(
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
            return new GptImage26SunburstRequestModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage26SunburstRequestModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage26SunburstRequestModelId ReadAsPropertyName(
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
            return new GptImage26SunburstRequestModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage26SunburstRequestModelId value,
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
        public const string GptImage26Sunburst = "gpt-image-2.6-sunburst";
    }
}
