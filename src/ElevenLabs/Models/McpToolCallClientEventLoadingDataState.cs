using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(McpToolCallClientEventLoadingDataState.McpToolCallClientEventLoadingDataStateSerializer)
)]
[Serializable]
public readonly record struct McpToolCallClientEventLoadingDataState : IStringEnum
{
    public static readonly McpToolCallClientEventLoadingDataState Loading = new(Values.Loading);

    public McpToolCallClientEventLoadingDataState(string value)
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
    public static McpToolCallClientEventLoadingDataState FromCustom(string value)
    {
        return new McpToolCallClientEventLoadingDataState(value);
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

    public static bool operator ==(McpToolCallClientEventLoadingDataState value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(McpToolCallClientEventLoadingDataState value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(McpToolCallClientEventLoadingDataState value) =>
        value.Value;

    public static explicit operator McpToolCallClientEventLoadingDataState(string value) =>
        new(value);

    internal class McpToolCallClientEventLoadingDataStateSerializer
        : JsonConverter<McpToolCallClientEventLoadingDataState>
    {
        public override McpToolCallClientEventLoadingDataState Read(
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
            return new McpToolCallClientEventLoadingDataState(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            McpToolCallClientEventLoadingDataState value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override McpToolCallClientEventLoadingDataState ReadAsPropertyName(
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
            return new McpToolCallClientEventLoadingDataState(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            McpToolCallClientEventLoadingDataState value,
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
        public const string Loading = "loading";
    }
}
