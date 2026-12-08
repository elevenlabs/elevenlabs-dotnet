using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(McpToolCallClientEventFailureDataState.McpToolCallClientEventFailureDataStateSerializer)
)]
[Serializable]
public readonly record struct McpToolCallClientEventFailureDataState : IStringEnum
{
    public static readonly McpToolCallClientEventFailureDataState Failure = new(Values.Failure);

    public McpToolCallClientEventFailureDataState(string value)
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
    public static McpToolCallClientEventFailureDataState FromCustom(string value)
    {
        return new McpToolCallClientEventFailureDataState(value);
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

    public static bool operator ==(McpToolCallClientEventFailureDataState value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(McpToolCallClientEventFailureDataState value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(McpToolCallClientEventFailureDataState value) =>
        value.Value;

    public static explicit operator McpToolCallClientEventFailureDataState(string value) =>
        new(value);

    internal class McpToolCallClientEventFailureDataStateSerializer
        : JsonConverter<McpToolCallClientEventFailureDataState>
    {
        public override McpToolCallClientEventFailureDataState Read(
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
            return new McpToolCallClientEventFailureDataState(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            McpToolCallClientEventFailureDataState value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override McpToolCallClientEventFailureDataState ReadAsPropertyName(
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
            return new McpToolCallClientEventFailureDataState(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            McpToolCallClientEventFailureDataState value,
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
        public const string Failure = "failure";
    }
}
