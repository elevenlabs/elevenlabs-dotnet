using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(McpToolCallClientEventSuccessDataState.McpToolCallClientEventSuccessDataStateSerializer)
)]
[Serializable]
public readonly record struct McpToolCallClientEventSuccessDataState : IStringEnum
{
    public static readonly McpToolCallClientEventSuccessDataState Success = new(Values.Success);

    public McpToolCallClientEventSuccessDataState(string value)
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
    public static McpToolCallClientEventSuccessDataState FromCustom(string value)
    {
        return new McpToolCallClientEventSuccessDataState(value);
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

    public static bool operator ==(McpToolCallClientEventSuccessDataState value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(McpToolCallClientEventSuccessDataState value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(McpToolCallClientEventSuccessDataState value) =>
        value.Value;

    public static explicit operator McpToolCallClientEventSuccessDataState(string value) =>
        new(value);

    internal class McpToolCallClientEventSuccessDataStateSerializer
        : JsonConverter<McpToolCallClientEventSuccessDataState>
    {
        public override McpToolCallClientEventSuccessDataState Read(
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
            return new McpToolCallClientEventSuccessDataState(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            McpToolCallClientEventSuccessDataState value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override McpToolCallClientEventSuccessDataState ReadAsPropertyName(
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
            return new McpToolCallClientEventSuccessDataState(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            McpToolCallClientEventSuccessDataState value,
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
        public const string Success = "success";
    }
}
