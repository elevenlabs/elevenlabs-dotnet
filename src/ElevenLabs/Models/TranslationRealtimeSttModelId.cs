using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Speech-to-text model used to transcribe the source audio. 'scribe_v3_live_medical' improves accuracy on medical terminology.</summary>
[JsonConverter(typeof(TranslationRealtimeSttModelId.TranslationRealtimeSttModelIdSerializer))]
[Serializable]
public readonly record struct TranslationRealtimeSttModelId : IStringEnum
{
    public static readonly TranslationRealtimeSttModelId ScribeV3Live = new(Values.ScribeV3Live);

    public static readonly TranslationRealtimeSttModelId ScribeV3LiveMedical = new(
        Values.ScribeV3LiveMedical
    );

    public TranslationRealtimeSttModelId(string value)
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
    public static TranslationRealtimeSttModelId FromCustom(string value)
    {
        return new TranslationRealtimeSttModelId(value);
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

    public static bool operator ==(TranslationRealtimeSttModelId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(TranslationRealtimeSttModelId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(TranslationRealtimeSttModelId value) => value.Value;

    public static explicit operator TranslationRealtimeSttModelId(string value) => new(value);

    internal class TranslationRealtimeSttModelIdSerializer
        : JsonConverter<TranslationRealtimeSttModelId>
    {
        public override TranslationRealtimeSttModelId Read(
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
            return new TranslationRealtimeSttModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TranslationRealtimeSttModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override TranslationRealtimeSttModelId ReadAsPropertyName(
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
            return new TranslationRealtimeSttModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TranslationRealtimeSttModelId value,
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
        public const string ScribeV3Live = "scribe_v3_live";

        public const string ScribeV3LiveMedical = "scribe_v3_live_medical";
    }
}
