using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(
    typeof(ResellerEmailBrandingUpdateLanguage.ResellerEmailBrandingUpdateLanguageSerializer)
)]
[Serializable]
public readonly record struct ResellerEmailBrandingUpdateLanguage : IStringEnum
{
    public static readonly ResellerEmailBrandingUpdateLanguage En = new(Values.En);

    public static readonly ResellerEmailBrandingUpdateLanguage PtBr = new(Values.PtBr);

    public ResellerEmailBrandingUpdateLanguage(string value)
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
    public static ResellerEmailBrandingUpdateLanguage FromCustom(string value)
    {
        return new ResellerEmailBrandingUpdateLanguage(value);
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

    public static bool operator ==(ResellerEmailBrandingUpdateLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ResellerEmailBrandingUpdateLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ResellerEmailBrandingUpdateLanguage value) =>
        value.Value;

    public static explicit operator ResellerEmailBrandingUpdateLanguage(string value) => new(value);

    internal class ResellerEmailBrandingUpdateLanguageSerializer
        : JsonConverter<ResellerEmailBrandingUpdateLanguage>
    {
        public override ResellerEmailBrandingUpdateLanguage Read(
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
            return new ResellerEmailBrandingUpdateLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResellerEmailBrandingUpdateLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ResellerEmailBrandingUpdateLanguage ReadAsPropertyName(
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
            return new ResellerEmailBrandingUpdateLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResellerEmailBrandingUpdateLanguage value,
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
