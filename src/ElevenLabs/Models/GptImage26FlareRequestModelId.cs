using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The model to use for the generation.</summary>
[JsonConverter(typeof(GptImage26FlareRequestModelId.GptImage26FlareRequestModelIdSerializer))]
[Serializable]
public readonly record struct GptImage26FlareRequestModelId : IStringEnum
{
    public static readonly GptImage26FlareRequestModelId GptImage26Flare = new(
        Values.GptImage26Flare
    );

    public GptImage26FlareRequestModelId(string value)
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
    public static GptImage26FlareRequestModelId FromCustom(string value)
    {
        return new GptImage26FlareRequestModelId(value);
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

    public static bool operator ==(GptImage26FlareRequestModelId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GptImage26FlareRequestModelId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GptImage26FlareRequestModelId value) => value.Value;

    public static explicit operator GptImage26FlareRequestModelId(string value) => new(value);

    internal class GptImage26FlareRequestModelIdSerializer
        : JsonConverter<GptImage26FlareRequestModelId>
    {
        public override GptImage26FlareRequestModelId Read(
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
            return new GptImage26FlareRequestModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GptImage26FlareRequestModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GptImage26FlareRequestModelId ReadAsPropertyName(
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
            return new GptImage26FlareRequestModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GptImage26FlareRequestModelId value,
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
        public const string GptImage26Flare = "gpt-image-2.6-flare";
    }
}
