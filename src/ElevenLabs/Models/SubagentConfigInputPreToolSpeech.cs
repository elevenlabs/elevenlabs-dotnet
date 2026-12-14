using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Whether the agent says a short line before it runs a sub-agent. 'force' always asks it to, 'off' never does.</summary>
[JsonConverter(typeof(SubagentConfigInputPreToolSpeech.SubagentConfigInputPreToolSpeechSerializer))]
[Serializable]
public readonly record struct SubagentConfigInputPreToolSpeech : IStringEnum
{
    public static readonly SubagentConfigInputPreToolSpeech Force = new(Values.Force);

    public static readonly SubagentConfigInputPreToolSpeech Off = new(Values.Off);

    public SubagentConfigInputPreToolSpeech(string value)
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
    public static SubagentConfigInputPreToolSpeech FromCustom(string value)
    {
        return new SubagentConfigInputPreToolSpeech(value);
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

    public static bool operator ==(SubagentConfigInputPreToolSpeech value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SubagentConfigInputPreToolSpeech value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SubagentConfigInputPreToolSpeech value) => value.Value;

    public static explicit operator SubagentConfigInputPreToolSpeech(string value) => new(value);

    internal class SubagentConfigInputPreToolSpeechSerializer
        : JsonConverter<SubagentConfigInputPreToolSpeech>
    {
        public override SubagentConfigInputPreToolSpeech Read(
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
            return new SubagentConfigInputPreToolSpeech(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SubagentConfigInputPreToolSpeech value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SubagentConfigInputPreToolSpeech ReadAsPropertyName(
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
            return new SubagentConfigInputPreToolSpeech(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SubagentConfigInputPreToolSpeech value,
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
        public const string Force = "force";

        public const string Off = "off";
    }
}
