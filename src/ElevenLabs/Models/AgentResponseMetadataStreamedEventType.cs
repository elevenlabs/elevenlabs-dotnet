using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(AgentResponseMetadataStreamedEventType.AgentResponseMetadataStreamedEventTypeSerializer)
)]
[Serializable]
public readonly record struct AgentResponseMetadataStreamedEventType : IStringEnum
{
    public static readonly AgentResponseMetadataStreamedEventType AgentResponseMetadata = new(
        Values.AgentResponseMetadata
    );

    public AgentResponseMetadataStreamedEventType(string value)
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
    public static AgentResponseMetadataStreamedEventType FromCustom(string value)
    {
        return new AgentResponseMetadataStreamedEventType(value);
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

    public static bool operator ==(AgentResponseMetadataStreamedEventType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentResponseMetadataStreamedEventType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentResponseMetadataStreamedEventType value) =>
        value.Value;

    public static explicit operator AgentResponseMetadataStreamedEventType(string value) =>
        new(value);

    internal class AgentResponseMetadataStreamedEventTypeSerializer
        : JsonConverter<AgentResponseMetadataStreamedEventType>
    {
        public override AgentResponseMetadataStreamedEventType Read(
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
            return new AgentResponseMetadataStreamedEventType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentResponseMetadataStreamedEventType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentResponseMetadataStreamedEventType ReadAsPropertyName(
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
            return new AgentResponseMetadataStreamedEventType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentResponseMetadataStreamedEventType value,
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
        public const string AgentResponseMetadata = "agent_response_metadata";
    }
}
