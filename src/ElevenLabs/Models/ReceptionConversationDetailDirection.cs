using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(ReceptionConversationDetailDirection.ReceptionConversationDetailDirectionSerializer)
)]
[Serializable]
public readonly record struct ReceptionConversationDetailDirection : IStringEnum
{
    public static readonly ReceptionConversationDetailDirection Inbound = new(Values.Inbound);

    public static readonly ReceptionConversationDetailDirection Outbound = new(Values.Outbound);

    public ReceptionConversationDetailDirection(string value)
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
    public static ReceptionConversationDetailDirection FromCustom(string value)
    {
        return new ReceptionConversationDetailDirection(value);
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

    public static bool operator ==(ReceptionConversationDetailDirection value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionConversationDetailDirection value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionConversationDetailDirection value) =>
        value.Value;

    public static explicit operator ReceptionConversationDetailDirection(string value) =>
        new(value);

    internal class ReceptionConversationDetailDirectionSerializer
        : JsonConverter<ReceptionConversationDetailDirection>
    {
        public override ReceptionConversationDetailDirection Read(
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
            return new ReceptionConversationDetailDirection(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionConversationDetailDirection value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionConversationDetailDirection ReadAsPropertyName(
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
            return new ReceptionConversationDetailDirection(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionConversationDetailDirection value,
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
        public const string Inbound = "inbound";

        public const string Outbound = "outbound";
    }
}
