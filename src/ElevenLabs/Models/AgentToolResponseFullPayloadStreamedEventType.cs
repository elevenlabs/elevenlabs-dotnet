using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(AgentToolResponseFullPayloadStreamedEventType.AgentToolResponseFullPayloadStreamedEventTypeSerializer)
)]
[Serializable]
public readonly record struct AgentToolResponseFullPayloadStreamedEventType : IStringEnum
{
    public static readonly AgentToolResponseFullPayloadStreamedEventType AgentToolResponseFullPayload =
        new(Values.AgentToolResponseFullPayload);

    public AgentToolResponseFullPayloadStreamedEventType(string value)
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
    public static AgentToolResponseFullPayloadStreamedEventType FromCustom(string value)
    {
        return new AgentToolResponseFullPayloadStreamedEventType(value);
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

    public static bool operator ==(
        AgentToolResponseFullPayloadStreamedEventType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        AgentToolResponseFullPayloadStreamedEventType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(AgentToolResponseFullPayloadStreamedEventType value) =>
        value.Value;

    public static explicit operator AgentToolResponseFullPayloadStreamedEventType(string value) =>
        new(value);

    internal class AgentToolResponseFullPayloadStreamedEventTypeSerializer
        : JsonConverter<AgentToolResponseFullPayloadStreamedEventType>
    {
        public override AgentToolResponseFullPayloadStreamedEventType Read(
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
            return new AgentToolResponseFullPayloadStreamedEventType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentToolResponseFullPayloadStreamedEventType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentToolResponseFullPayloadStreamedEventType ReadAsPropertyName(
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
            return new AgentToolResponseFullPayloadStreamedEventType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentToolResponseFullPayloadStreamedEventType value,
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
        public const string AgentToolResponseFullPayload = "agent_tool_response_full_payload";
    }
}
