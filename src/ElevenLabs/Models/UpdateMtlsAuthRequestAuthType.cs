using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(UpdateMtlsAuthRequestAuthType.UpdateMtlsAuthRequestAuthTypeSerializer))]
[Serializable]
public readonly record struct UpdateMtlsAuthRequestAuthType : IStringEnum
{
    public static readonly UpdateMtlsAuthRequestAuthType Mtls = new(Values.Mtls);

    public UpdateMtlsAuthRequestAuthType(string value)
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
    public static UpdateMtlsAuthRequestAuthType FromCustom(string value)
    {
        return new UpdateMtlsAuthRequestAuthType(value);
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

    public static bool operator ==(UpdateMtlsAuthRequestAuthType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateMtlsAuthRequestAuthType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateMtlsAuthRequestAuthType value) => value.Value;

    public static explicit operator UpdateMtlsAuthRequestAuthType(string value) => new(value);

    internal class UpdateMtlsAuthRequestAuthTypeSerializer
        : JsonConverter<UpdateMtlsAuthRequestAuthType>
    {
        public override UpdateMtlsAuthRequestAuthType Read(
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
            return new UpdateMtlsAuthRequestAuthType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateMtlsAuthRequestAuthType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateMtlsAuthRequestAuthType ReadAsPropertyName(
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
            return new UpdateMtlsAuthRequestAuthType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateMtlsAuthRequestAuthType value,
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
        public const string Mtls = "mtls";
    }
}
