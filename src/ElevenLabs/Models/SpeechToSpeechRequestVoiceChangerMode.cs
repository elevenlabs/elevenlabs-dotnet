using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Only usable with Voice Changer v2 models. "speech" matches the source register to the voice; "singing" keeps the sung key (octave lock) and renders with the singing model.</summary>
[JsonConverter(
    typeof(SpeechToSpeechRequestVoiceChangerMode.SpeechToSpeechRequestVoiceChangerModeSerializer)
)]
[Serializable]
public readonly record struct SpeechToSpeechRequestVoiceChangerMode : IStringEnum
{
    public static readonly SpeechToSpeechRequestVoiceChangerMode Speech = new(Values.Speech);

    public static readonly SpeechToSpeechRequestVoiceChangerMode Singing = new(Values.Singing);

    public SpeechToSpeechRequestVoiceChangerMode(string value)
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
    public static SpeechToSpeechRequestVoiceChangerMode FromCustom(string value)
    {
        return new SpeechToSpeechRequestVoiceChangerMode(value);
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

    public static bool operator ==(SpeechToSpeechRequestVoiceChangerMode value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechToSpeechRequestVoiceChangerMode value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechToSpeechRequestVoiceChangerMode value) =>
        value.Value;

    public static explicit operator SpeechToSpeechRequestVoiceChangerMode(string value) =>
        new(value);

    internal class SpeechToSpeechRequestVoiceChangerModeSerializer
        : JsonConverter<SpeechToSpeechRequestVoiceChangerMode>
    {
        public override SpeechToSpeechRequestVoiceChangerMode Read(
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
            return new SpeechToSpeechRequestVoiceChangerMode(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechToSpeechRequestVoiceChangerMode value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechToSpeechRequestVoiceChangerMode ReadAsPropertyName(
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
            return new SpeechToSpeechRequestVoiceChangerMode(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechToSpeechRequestVoiceChangerMode value,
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
        public const string Speech = "speech";

        public const string Singing = "singing";
    }
}
