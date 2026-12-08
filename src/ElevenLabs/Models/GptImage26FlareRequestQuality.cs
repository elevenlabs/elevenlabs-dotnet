using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The quality of the output image.</summary>
[JsonConverter(typeof(GptImage26FlareRequestQuality.GptImage26FlareRequestQualitySerializer))]
[Serializable]
public readonly record struct GptImage26FlareRequestQuality : IStringEnum
{
    public static readonly GptImage26FlareRequestQuality Low = new(Values.Low);

    public static readonly GptImage26FlareRequestQuality Medium = new(Values.Medium);

    public static readonly GptImage26FlareRequestQuality High = new(Values.High);

    public static readonly GptImage26FlareRequestQuality Xhigh = new(Values.Xhigh);

    public static readonly GptImage26FlareRequestQuality Max = new(Values.Max);

    public GptImage26FlareRequestQuality(string value)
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
    public static GptImage26FlareRequestQuality FromCustom(string value)
    {
        return new GptImage26FlareRequestQuality(value);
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

    public static bool operator ==(GptImage26FlareRequestQuality value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage26FlareRequestQuality value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage26FlareRequestQuality value) => value.Value;

    public static explicit operator GptImage26FlareRequestQuality(string value) => new(value);

    internal class GptImage26FlareRequestQualitySerializer
        : JsonConverter<GptImage26FlareRequestQuality>
    {
        public override GptImage26FlareRequestQuality Read(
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
            return new GptImage26FlareRequestQuality(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage26FlareRequestQuality value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage26FlareRequestQuality ReadAsPropertyName(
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
            return new GptImage26FlareRequestQuality(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage26FlareRequestQuality value,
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
        public const string Low = "low";

        public const string Medium = "medium";

        public const string High = "high";

        public const string Xhigh = "xhigh";

        public const string Max = "max";
    }
}
