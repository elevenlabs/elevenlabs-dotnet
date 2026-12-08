using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(AgentIssueStatus.AgentIssueStatusSerializer))]
[Serializable]
public readonly record struct AgentIssueStatus : IStringEnum
{
    public static readonly AgentIssueStatus Open = new(Values.Open);

    public static readonly AgentIssueStatus InProgress = new(Values.InProgress);

    public static readonly AgentIssueStatus Resolved = new(Values.Resolved);

    public static readonly AgentIssueStatus Cancelled = new(Values.Cancelled);

    public static readonly AgentIssueStatus Merged = new(Values.Merged);

    public AgentIssueStatus(string value)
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
    public static AgentIssueStatus FromCustom(string value)
    {
        return new AgentIssueStatus(value);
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

    public static bool operator ==(AgentIssueStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentIssueStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentIssueStatus value) => value.Value;

    public static explicit operator AgentIssueStatus(string value) => new(value);

    internal class AgentIssueStatusSerializer : JsonConverter<AgentIssueStatus>
    {
        public override AgentIssueStatus Read(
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
            return new AgentIssueStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentIssueStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentIssueStatus ReadAsPropertyName(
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
            return new AgentIssueStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentIssueStatus value,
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
        public const string Open = "open";

        public const string InProgress = "in_progress";

        public const string Resolved = "resolved";

        public const string Cancelled = "cancelled";

        public const string Merged = "merged";
    }
}
