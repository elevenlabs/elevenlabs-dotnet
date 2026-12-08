using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(AgentIssueSortBy.AgentIssueSortBySerializer))]
[Serializable]
public readonly record struct AgentIssueSortBy : IStringEnum
{
    public static readonly AgentIssueSortBy CreatedAt = new(Values.CreatedAt);

    public static readonly AgentIssueSortBy Priority = new(Values.Priority);

    public static readonly AgentIssueSortBy LastReported = new(Values.LastReported);

    public AgentIssueSortBy(string value)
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
    public static AgentIssueSortBy FromCustom(string value)
    {
        return new AgentIssueSortBy(value);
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

    public static bool operator ==(AgentIssueSortBy value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentIssueSortBy value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentIssueSortBy value) => value.Value;

    public static explicit operator AgentIssueSortBy(string value) => new(value);

    internal class AgentIssueSortBySerializer : JsonConverter<AgentIssueSortBy>
    {
        public override AgentIssueSortBy Read(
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
            return new AgentIssueSortBy(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentIssueSortBy value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentIssueSortBy ReadAsPropertyName(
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
            return new AgentIssueSortBy(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentIssueSortBy value,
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
        public const string CreatedAt = "created_at";

        public const string Priority = "priority";

        public const string LastReported = "last_reported";
    }
}
