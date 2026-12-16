using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Model to use for the remix. Possible values: eleven_ttv_v3, eleven_ttv_v4.</summary>
[JsonConverter(typeof(VoiceRemixRequestModelModelId.VoiceRemixRequestModelModelIdSerializer))]
[Serializable]
public readonly record struct VoiceRemixRequestModelModelId : IStringEnum
{
    public static readonly VoiceRemixRequestModelModelId ElevenTtvV3 = new(Values.ElevenTtvV3);

    public static readonly VoiceRemixRequestModelModelId ElevenTtvV4 = new(Values.ElevenTtvV4);

    public VoiceRemixRequestModelModelId(string value)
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
    public static VoiceRemixRequestModelModelId FromCustom(string value)
    {
        return new VoiceRemixRequestModelModelId(value);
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

    public static bool operator ==(VoiceRemixRequestModelModelId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(VoiceRemixRequestModelModelId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(VoiceRemixRequestModelModelId value) => value.Value;

    public static explicit operator VoiceRemixRequestModelModelId(string value) => new(value);

    internal class VoiceRemixRequestModelModelIdSerializer
        : JsonConverter<VoiceRemixRequestModelModelId>
    {
        public override VoiceRemixRequestModelModelId Read(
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
            return new VoiceRemixRequestModelModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            VoiceRemixRequestModelModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override VoiceRemixRequestModelModelId ReadAsPropertyName(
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
            return new VoiceRemixRequestModelModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            VoiceRemixRequestModelModelId value,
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
        public const string ElevenTtvV3 = "eleven_ttv_v3";

        public const string ElevenTtvV4 = "eleven_ttv_v4";
    }
}
