using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(ReceptionConversationDirection.ReceptionConversationDirectionSerializer))]
[Serializable]
public readonly record struct ReceptionConversationDirection : IStringEnum
{
    public static readonly ReceptionConversationDirection Inbound = new(Values.Inbound);

    public static readonly ReceptionConversationDirection Outbound = new(Values.Outbound);

    public ReceptionConversationDirection(string value)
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
    public static ReceptionConversationDirection FromCustom(string value)
    {
        return new ReceptionConversationDirection(value);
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

    public static bool operator ==(ReceptionConversationDirection value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionConversationDirection value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionConversationDirection value) => value.Value;

    public static explicit operator ReceptionConversationDirection(string value) => new(value);

    internal class ReceptionConversationDirectionSerializer
        : JsonConverter<ReceptionConversationDirection>
    {
        public override ReceptionConversationDirection Read(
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
            return new ReceptionConversationDirection(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionConversationDirection value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionConversationDirection ReadAsPropertyName(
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
            return new ReceptionConversationDirection(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionConversationDirection value,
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
