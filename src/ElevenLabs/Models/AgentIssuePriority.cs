using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(AgentIssuePriority.AgentIssuePrioritySerializer))]
[Serializable]
public readonly record struct AgentIssuePriority : IStringEnum
{
    public static readonly AgentIssuePriority Low = new(Values.Low);

    public static readonly AgentIssuePriority Medium = new(Values.Medium);

    public static readonly AgentIssuePriority High = new(Values.High);

    public static readonly AgentIssuePriority Urgent = new(Values.Urgent);

    public AgentIssuePriority(string value)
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
    public static AgentIssuePriority FromCustom(string value)
    {
        return new AgentIssuePriority(value);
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

    public static bool operator ==(AgentIssuePriority value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentIssuePriority value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentIssuePriority value) => value.Value;

    public static explicit operator AgentIssuePriority(string value) => new(value);

    internal class AgentIssuePrioritySerializer : JsonConverter<AgentIssuePriority>
    {
        public override AgentIssuePriority Read(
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
            return new AgentIssuePriority(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentIssuePriority value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentIssuePriority ReadAsPropertyName(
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
            return new AgentIssuePriority(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentIssuePriority value,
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
        public const string Low = "low";

        public const string Medium = "medium";

        public const string High = "high";

        public const string Urgent = "urgent";
    }
}
