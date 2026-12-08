using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(typeof(GetWelcomeEmailRequestLanguage.GetWelcomeEmailRequestLanguageSerializer))]
[Serializable]
public readonly record struct GetWelcomeEmailRequestLanguage : IStringEnum
{
    public static readonly GetWelcomeEmailRequestLanguage En = new(Values.En);

    public static readonly GetWelcomeEmailRequestLanguage PtBr = new(Values.PtBr);

    public GetWelcomeEmailRequestLanguage(string value)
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
    public static GetWelcomeEmailRequestLanguage FromCustom(string value)
    {
        return new GetWelcomeEmailRequestLanguage(value);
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

    public static bool operator ==(GetWelcomeEmailRequestLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GetWelcomeEmailRequestLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GetWelcomeEmailRequestLanguage value) => value.Value;

    public static explicit operator GetWelcomeEmailRequestLanguage(string value) => new(value);

    internal class GetWelcomeEmailRequestLanguageSerializer
        : JsonConverter<GetWelcomeEmailRequestLanguage>
    {
        public override GetWelcomeEmailRequestLanguage Read(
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
            return new GetWelcomeEmailRequestLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetWelcomeEmailRequestLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetWelcomeEmailRequestLanguage ReadAsPropertyName(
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
            return new GetWelcomeEmailRequestLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetWelcomeEmailRequestLanguage value,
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
