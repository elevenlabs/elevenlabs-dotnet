using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Public key use.</summary>
[JsonConverter(typeof(SpeechEnginePublicJwkUse.SpeechEnginePublicJwkUseSerializer))]
[Serializable]
public readonly record struct SpeechEnginePublicJwkUse : IStringEnum
{
    public static readonly SpeechEnginePublicJwkUse Sig = new(Values.Sig);

    public SpeechEnginePublicJwkUse(string value)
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
    public static SpeechEnginePublicJwkUse FromCustom(string value)
    {
        return new SpeechEnginePublicJwkUse(value);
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

    public static bool operator ==(SpeechEnginePublicJwkUse value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SpeechEnginePublicJwkUse value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SpeechEnginePublicJwkUse value) => value.Value;

    public static explicit operator SpeechEnginePublicJwkUse(string value) => new(value);

    internal class SpeechEnginePublicJwkUseSerializer : JsonConverter<SpeechEnginePublicJwkUse>
    {
        public override SpeechEnginePublicJwkUse Read(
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
            return new SpeechEnginePublicJwkUse(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkUse value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SpeechEnginePublicJwkUse ReadAsPropertyName(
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
            return new SpeechEnginePublicJwkUse(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SpeechEnginePublicJwkUse value,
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
        public const string Sig = "sig";
    }
}
