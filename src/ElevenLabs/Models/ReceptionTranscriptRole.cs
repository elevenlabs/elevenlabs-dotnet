using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(ReceptionTranscriptRole.ReceptionTranscriptRoleSerializer))]
[Serializable]
public readonly record struct ReceptionTranscriptRole : IStringEnum
{
    public static readonly ReceptionTranscriptRole Receptionist = new(Values.Receptionist);

    public static readonly ReceptionTranscriptRole Caller = new(Values.Caller);

    public ReceptionTranscriptRole(string value)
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
    public static ReceptionTranscriptRole FromCustom(string value)
    {
        return new ReceptionTranscriptRole(value);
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

    public static bool operator ==(ReceptionTranscriptRole value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionTranscriptRole value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionTranscriptRole value) => value.Value;

    public static explicit operator ReceptionTranscriptRole(string value) => new(value);

    internal class ReceptionTranscriptRoleSerializer : JsonConverter<ReceptionTranscriptRole>
    {
        public override ReceptionTranscriptRole Read(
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
            return new ReceptionTranscriptRole(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionTranscriptRole value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionTranscriptRole ReadAsPropertyName(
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
            return new ReceptionTranscriptRole(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionTranscriptRole value,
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
        public const string Receptionist = "receptionist";

        public const string Caller = "caller";
    }
}
