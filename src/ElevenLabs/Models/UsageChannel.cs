using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(UsageChannel.UsageChannelSerializer))]
[Serializable]
public readonly record struct UsageChannel : IStringEnum
{
    public static readonly UsageChannel Phone = new(Values.Phone);

    public static readonly UsageChannel WebVoice = new(Values.WebVoice);

    public static readonly UsageChannel HumanFirst = new(Values.HumanFirst);

    public static readonly UsageChannel ChatMessage = new(Values.ChatMessage);

    public UsageChannel(string value)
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
    public static UsageChannel FromCustom(string value)
    {
        return new UsageChannel(value);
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

    public static bool operator ==(UsageChannel value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UsageChannel value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UsageChannel value) => value.Value;

    public static explicit operator UsageChannel(string value) => new(value);

    internal class UsageChannelSerializer : JsonConverter<UsageChannel>
    {
        public override UsageChannel Read(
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
            return new UsageChannel(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UsageChannel value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UsageChannel ReadAsPropertyName(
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
            return new UsageChannel(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UsageChannel value,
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
        public const string Phone = "phone";

        public const string WebVoice = "web_voice";

        public const string HumanFirst = "human_first";

        public const string ChatMessage = "chat_message";
    }
}
