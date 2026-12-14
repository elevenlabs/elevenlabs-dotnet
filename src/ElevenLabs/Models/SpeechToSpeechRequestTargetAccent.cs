using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(SpeechToSpeechRequestTargetAccent.SpeechToSpeechRequestTargetAccentSerializer)
)]
[Serializable]
public readonly record struct SpeechToSpeechRequestTargetAccent : IStringEnum
{
    public static readonly SpeechToSpeechRequestTargetAccent American = new(Values.American);

    public static readonly SpeechToSpeechRequestTargetAccent British = new(Values.British);

    public static readonly SpeechToSpeechRequestTargetAccent Australian = new(Values.Australian);

    public static readonly SpeechToSpeechRequestTargetAccent Canadian = new(Values.Canadian);

    public static readonly SpeechToSpeechRequestTargetAccent Indian = new(Values.Indian);

    public static readonly SpeechToSpeechRequestTargetAccent Nigerian = new(Values.Nigerian);

    public static readonly SpeechToSpeechRequestTargetAccent Scottish = new(Values.Scottish);

    public static readonly SpeechToSpeechRequestTargetAccent SouthAfrican = new(
        Values.SouthAfrican
    );

    public SpeechToSpeechRequestTargetAccent(string value)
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
    public static SpeechToSpeechRequestTargetAccent FromCustom(string value)
    {
        return new SpeechToSpeechRequestTargetAccent(value);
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

    public static bool operator ==(SpeechToSpeechRequestTargetAccent value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechToSpeechRequestTargetAccent value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechToSpeechRequestTargetAccent value) => value.Value;

    public static explicit operator SpeechToSpeechRequestTargetAccent(string value) => new(value);

    internal class SpeechToSpeechRequestTargetAccentSerializer
        : JsonConverter<SpeechToSpeechRequestTargetAccent>
    {
        public override SpeechToSpeechRequestTargetAccent Read(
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
            return new SpeechToSpeechRequestTargetAccent(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechToSpeechRequestTargetAccent value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechToSpeechRequestTargetAccent ReadAsPropertyName(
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
            return new SpeechToSpeechRequestTargetAccent(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechToSpeechRequestTargetAccent value,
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
        public const string American = "american";

        public const string British = "british";

        public const string Australian = "australian";

        public const string Canadian = "canadian";

        public const string Indian = "indian";

        public const string Nigerian = "nigerian";

        public const string Scottish = "scottish";

        public const string SouthAfrican = "south_african";
    }
}
