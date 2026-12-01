using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(AgentSpeakerType.AgentSpeakerTypeSerializer))]
[Serializable]
public readonly record struct AgentSpeakerType : IStringEnum
{
    public static readonly AgentSpeakerType AgentSpeaker = new(Values.AgentSpeaker);

    public AgentSpeakerType(string value)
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
    public static AgentSpeakerType FromCustom(string value)
    {
        return new AgentSpeakerType(value);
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

    public static bool operator ==(AgentSpeakerType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentSpeakerType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentSpeakerType value) => value.Value;

    public static explicit operator AgentSpeakerType(string value) => new(value);

    internal class AgentSpeakerTypeSerializer : JsonConverter<AgentSpeakerType>
    {
        public override AgentSpeakerType Read(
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
            return new AgentSpeakerType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentSpeakerType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentSpeakerType ReadAsPropertyName(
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
            return new AgentSpeakerType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentSpeakerType value,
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
        public const string AgentSpeaker = "agent_speaker";
    }
}
