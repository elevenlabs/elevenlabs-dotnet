using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(SpeechToSpeechStreamRequestTargetAccent.SpeechToSpeechStreamRequestTargetAccentSerializer)
)]
[Serializable]
public readonly record struct SpeechToSpeechStreamRequestTargetAccent : IStringEnum
{
    public static readonly SpeechToSpeechStreamRequestTargetAccent American = new(Values.American);

    public static readonly SpeechToSpeechStreamRequestTargetAccent British = new(Values.British);

    public static readonly SpeechToSpeechStreamRequestTargetAccent Australian = new(
        Values.Australian
    );

    public static readonly SpeechToSpeechStreamRequestTargetAccent Canadian = new(Values.Canadian);

    public static readonly SpeechToSpeechStreamRequestTargetAccent Indian = new(Values.Indian);

    public static readonly SpeechToSpeechStreamRequestTargetAccent Nigerian = new(Values.Nigerian);

    public static readonly SpeechToSpeechStreamRequestTargetAccent Scottish = new(Values.Scottish);

    public static readonly SpeechToSpeechStreamRequestTargetAccent SouthAfrican = new(
        Values.SouthAfrican
    );

    public SpeechToSpeechStreamRequestTargetAccent(string value)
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
    public static SpeechToSpeechStreamRequestTargetAccent FromCustom(string value)
    {
        return new SpeechToSpeechStreamRequestTargetAccent(value);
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

    public static bool operator ==(SpeechToSpeechStreamRequestTargetAccent value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechToSpeechStreamRequestTargetAccent value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechToSpeechStreamRequestTargetAccent value) =>
        value.Value;

    public static explicit operator SpeechToSpeechStreamRequestTargetAccent(string value) =>
        new(value);

    internal class SpeechToSpeechStreamRequestTargetAccentSerializer
        : JsonConverter<SpeechToSpeechStreamRequestTargetAccent>
    {
        public override SpeechToSpeechStreamRequestTargetAccent Read(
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
            return new SpeechToSpeechStreamRequestTargetAccent(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechToSpeechStreamRequestTargetAccent value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechToSpeechStreamRequestTargetAccent ReadAsPropertyName(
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
            return new SpeechToSpeechStreamRequestTargetAccent(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechToSpeechStreamRequestTargetAccent value,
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
