using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(
    typeof(UpdateWelcomeEmailRequestLanguage.UpdateWelcomeEmailRequestLanguageSerializer)
)]
[Serializable]
public readonly record struct UpdateWelcomeEmailRequestLanguage : IStringEnum
{
    public static readonly UpdateWelcomeEmailRequestLanguage En = new(Values.En);

    public static readonly UpdateWelcomeEmailRequestLanguage PtBr = new(Values.PtBr);

    public UpdateWelcomeEmailRequestLanguage(string value)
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
    public static UpdateWelcomeEmailRequestLanguage FromCustom(string value)
    {
        return new UpdateWelcomeEmailRequestLanguage(value);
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

    public static bool operator ==(UpdateWelcomeEmailRequestLanguage value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateWelcomeEmailRequestLanguage value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateWelcomeEmailRequestLanguage value) => value.Value;

    public static explicit operator UpdateWelcomeEmailRequestLanguage(string value) => new(value);

    internal class UpdateWelcomeEmailRequestLanguageSerializer
        : JsonConverter<UpdateWelcomeEmailRequestLanguage>
    {
        public override UpdateWelcomeEmailRequestLanguage Read(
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
            return new UpdateWelcomeEmailRequestLanguage(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateWelcomeEmailRequestLanguage value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateWelcomeEmailRequestLanguage ReadAsPropertyName(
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
            return new UpdateWelcomeEmailRequestLanguage(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateWelcomeEmailRequestLanguage value,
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
