using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(IdentityVerificationMethod.IdentityVerificationMethodSerializer))]
[Serializable]
public readonly record struct IdentityVerificationMethod : IStringEnum
{
    public static readonly IdentityVerificationMethod Unverified = new(Values.Unverified);

    public static readonly IdentityVerificationMethod WorkspaceAsserted = new(
        Values.WorkspaceAsserted
    );

    public static readonly IdentityVerificationMethod ProviderAsserted = new(
        Values.ProviderAsserted
    );

    public static readonly IdentityVerificationMethod ChallengeVerified = new(
        Values.ChallengeVerified
    );

    public IdentityVerificationMethod(string value)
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
    public static IdentityVerificationMethod FromCustom(string value)
    {
        return new IdentityVerificationMethod(value);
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

    public static bool operator ==(IdentityVerificationMethod value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(IdentityVerificationMethod value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(IdentityVerificationMethod value) => value.Value;

    public static explicit operator IdentityVerificationMethod(string value) => new(value);

    internal class IdentityVerificationMethodSerializer : JsonConverter<IdentityVerificationMethod>
    {
        public override IdentityVerificationMethod Read(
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
            return new IdentityVerificationMethod(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            IdentityVerificationMethod value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override IdentityVerificationMethod ReadAsPropertyName(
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
            return new IdentityVerificationMethod(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            IdentityVerificationMethod value,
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
        public const string Unverified = "unverified";

        public const string WorkspaceAsserted = "workspace_asserted";

        public const string ProviderAsserted = "provider_asserted";

        public const string ChallengeVerified = "challenge_verified";
    }
}
