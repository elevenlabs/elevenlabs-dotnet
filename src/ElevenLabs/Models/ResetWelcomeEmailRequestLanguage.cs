using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(typeof(ResetWelcomeEmailRequestLanguage.ResetWelcomeEmailRequestLanguageSerializer))]
[Serializable]
public readonly record struct ResetWelcomeEmailRequestLanguage : IStringEnum
{
    public static readonly ResetWelcomeEmailRequestLanguage En = new(Values.En);

    public static readonly ResetWelcomeEmailRequestLanguage PtBr = new(Values.PtBr);

    public ResetWelcomeEmailRequestLanguage(string value)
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
    public static ResetWelcomeEmailRequestLanguage FromCustom(string value)
    {
        return new ResetWelcomeEmailRequestLanguage(value);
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

    public static bool operator ==(ResetWelcomeEmailRequestLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ResetWelcomeEmailRequestLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ResetWelcomeEmailRequestLanguage value) => value.Value;

    public static explicit operator ResetWelcomeEmailRequestLanguage(string value) => new(value);

    internal class ResetWelcomeEmailRequestLanguageSerializer
        : JsonConverter<ResetWelcomeEmailRequestLanguage>
    {
        public override ResetWelcomeEmailRequestLanguage Read(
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
            return new ResetWelcomeEmailRequestLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResetWelcomeEmailRequestLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ResetWelcomeEmailRequestLanguage ReadAsPropertyName(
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
            return new ResetWelcomeEmailRequestLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResetWelcomeEmailRequestLanguage value,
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
        public const string En = "en";

        public const string PtBr = "pt-br";
    }
}
