using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>JSON Web Key type (RFC 9964 Algorithm Key Pair).</summary>
[JsonConverter(typeof(SpeechEnginePublicJwkKty.SpeechEnginePublicJwkKtySerializer))]
[Serializable]
public readonly record struct SpeechEnginePublicJwkKty : IStringEnum
{
    public static readonly SpeechEnginePublicJwkKty Akp = new(Values.Akp);

    public SpeechEnginePublicJwkKty(string value)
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
    public static SpeechEnginePublicJwkKty FromCustom(string value)
    {
        return new SpeechEnginePublicJwkKty(value);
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

    public static bool operator ==(SpeechEnginePublicJwkKty value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechEnginePublicJwkKty value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechEnginePublicJwkKty value) => value.Value;

    public static explicit operator SpeechEnginePublicJwkKty(string value) => new(value);

    internal class SpeechEnginePublicJwkKtySerializer : JsonConverter<SpeechEnginePublicJwkKty>
    {
        public override SpeechEnginePublicJwkKty Read(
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
            return new SpeechEnginePublicJwkKty(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkKty value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechEnginePublicJwkKty ReadAsPropertyName(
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
            return new SpeechEnginePublicJwkKty(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkKty value,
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
        public const string Akp = "AKP";
    }
}
