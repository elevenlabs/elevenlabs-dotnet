using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(LlmChargeType.LlmChargeTypeSerializer))]
[Serializable]
public readonly record struct LlmChargeType : IStringEnum
{
    public static readonly LlmChargeType LlmInputTokens = new(Values.LlmInputTokens);

    public static readonly LlmChargeType LlmOutputTokens = new(Values.LlmOutputTokens);

    public static readonly LlmChargeType LlmInputCacheReadTokens = new(
        Values.LlmInputCacheReadTokens
    );

    public static readonly LlmChargeType LlmInputCacheWriteTokens = new(
        Values.LlmInputCacheWriteTokens
    );

    public LlmChargeType(string value)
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
    public static LlmChargeType FromCustom(string value)
    {
        return new LlmChargeType(value);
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

    public static bool operator ==(LlmChargeType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(LlmChargeType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(LlmChargeType value) => value.Value;

    public static explicit operator LlmChargeType(string value) => new(value);

    internal class LlmChargeTypeSerializer : JsonConverter<LlmChargeType>
    {
        public override LlmChargeType Read(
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
            return new LlmChargeType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            LlmChargeType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override LlmChargeType ReadAsPropertyName(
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
            return new LlmChargeType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            LlmChargeType value,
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
        public const string LlmInputTokens = "llm_input_tokens";

        public const string LlmOutputTokens = "llm_output_tokens";

        public const string LlmInputCacheReadTokens = "llm_input_cache_read_tokens";

        public const string LlmInputCacheWriteTokens = "llm_input_cache_write_tokens";
    }
}
