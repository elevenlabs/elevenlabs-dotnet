using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>JWT signing algorithm (NIST FIPS 204 / RFC 9964).</summary>
[JsonConverter(typeof(SpeechEnginePublicJwkAlg.SpeechEnginePublicJwkAlgSerializer))]
[Serializable]
public readonly record struct SpeechEnginePublicJwkAlg : IStringEnum
{
    public static readonly SpeechEnginePublicJwkAlg MlDsa44 = new(Values.MlDsa44);

    public SpeechEnginePublicJwkAlg(string value)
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
    public static SpeechEnginePublicJwkAlg FromCustom(string value)
    {
        return new SpeechEnginePublicJwkAlg(value);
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

    public static bool operator ==(SpeechEnginePublicJwkAlg value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechEnginePublicJwkAlg value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechEnginePublicJwkAlg value) => value.Value;

    public static explicit operator SpeechEnginePublicJwkAlg(string value) => new(value);

    internal class SpeechEnginePublicJwkAlgSerializer : JsonConverter<SpeechEnginePublicJwkAlg>
    {
        public override SpeechEnginePublicJwkAlg Read(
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
            return new SpeechEnginePublicJwkAlg(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkAlg value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechEnginePublicJwkAlg ReadAsPropertyName(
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
            return new SpeechEnginePublicJwkAlg(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkAlg value,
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
        public const string MlDsa44 = "ML-DSA-44";
    }
}
