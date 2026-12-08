using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(ResellerWelcomeEmailResponseLanguage.ResellerWelcomeEmailResponseLanguageSerializer)
)]
[Serializable]
public readonly record struct ResellerWelcomeEmailResponseLanguage : IStringEnum
{
    public static readonly ResellerWelcomeEmailResponseLanguage En = new(Values.En);

    public static readonly ResellerWelcomeEmailResponseLanguage PtBr = new(Values.PtBr);

    public ResellerWelcomeEmailResponseLanguage(string value)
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
    public static ResellerWelcomeEmailResponseLanguage FromCustom(string value)
    {
        return new ResellerWelcomeEmailResponseLanguage(value);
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

    public static bool operator ==(ResellerWelcomeEmailResponseLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ResellerWelcomeEmailResponseLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ResellerWelcomeEmailResponseLanguage value) =>
        value.Value;

    public static explicit operator ResellerWelcomeEmailResponseLanguage(string value) =>
        new(value);

    internal class ResellerWelcomeEmailResponseLanguageSerializer
        : JsonConverter<ResellerWelcomeEmailResponseLanguage>
    {
        public override ResellerWelcomeEmailResponseLanguage Read(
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
            return new ResellerWelcomeEmailResponseLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResellerWelcomeEmailResponseLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ResellerWelcomeEmailResponseLanguage ReadAsPropertyName(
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
            return new ResellerWelcomeEmailResponseLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResellerWelcomeEmailResponseLanguage value,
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
