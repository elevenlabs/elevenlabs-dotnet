using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(OAuth2PasswordGrantResponseAuthType.OAuth2PasswordGrantResponseAuthTypeSerializer)
)]
[Serializable]
public readonly record struct OAuth2PasswordGrantResponseAuthType : IStringEnum
{
    public static readonly OAuth2PasswordGrantResponseAuthType Oauth2PasswordGrant = new(
        Values.Oauth2PasswordGrant
    );

    public OAuth2PasswordGrantResponseAuthType(string value)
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
    public static OAuth2PasswordGrantResponseAuthType FromCustom(string value)
    {
        return new OAuth2PasswordGrantResponseAuthType(value);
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

    public static bool operator ==(OAuth2PasswordGrantResponseAuthType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OAuth2PasswordGrantResponseAuthType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OAuth2PasswordGrantResponseAuthType value) =>
        value.Value;

    public static explicit operator OAuth2PasswordGrantResponseAuthType(string value) => new(value);

    internal class OAuth2PasswordGrantResponseAuthTypeSerializer
        : JsonConverter<OAuth2PasswordGrantResponseAuthType>
    {
        public override OAuth2PasswordGrantResponseAuthType Read(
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
            return new OAuth2PasswordGrantResponseAuthType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OAuth2PasswordGrantResponseAuthType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OAuth2PasswordGrantResponseAuthType ReadAsPropertyName(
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
            return new OAuth2PasswordGrantResponseAuthType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OAuth2PasswordGrantResponseAuthType value,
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
        public const string Oauth2PasswordGrant = "oauth2_password_grant";
    }
}
