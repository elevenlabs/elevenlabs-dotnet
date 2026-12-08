using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(AgentIssueSource.AgentIssueSourceSerializer))]
[Serializable]
public readonly record struct AgentIssueSource : IStringEnum
{
    public static readonly AgentIssueSource Qa = new(Values.Qa);

    public static readonly AgentIssueSource Agent = new(Values.Agent);

    public static readonly AgentIssueSource Manual = new(Values.Manual);

    public AgentIssueSource(string value)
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
    public static AgentIssueSource FromCustom(string value)
    {
        return new AgentIssueSource(value);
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

    public static bool operator ==(AgentIssueSource value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentIssueSource value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentIssueSource value) => value.Value;

    public static explicit operator AgentIssueSource(string value) => new(value);

    internal class AgentIssueSourceSerializer : JsonConverter<AgentIssueSource>
    {
        public override AgentIssueSource Read(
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
            return new AgentIssueSource(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentIssueSource value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentIssueSource ReadAsPropertyName(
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
            return new AgentIssueSource(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentIssueSource value,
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
        public const string Qa = "qa";

        public const string Agent = "agent";

        public const string Manual = "manual";
    }
}
