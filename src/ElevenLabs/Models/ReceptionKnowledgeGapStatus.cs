using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(ReceptionKnowledgeGapStatus.ReceptionKnowledgeGapStatusSerializer))]
[Serializable]
public readonly record struct ReceptionKnowledgeGapStatus : IStringEnum
{
    public static readonly ReceptionKnowledgeGapStatus Open = new(Values.Open);

    public static readonly ReceptionKnowledgeGapStatus Answered = new(Values.Answered);

    public static readonly ReceptionKnowledgeGapStatus Dismissed = new(Values.Dismissed);

    public ReceptionKnowledgeGapStatus(string value)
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
    public static ReceptionKnowledgeGapStatus FromCustom(string value)
    {
        return new ReceptionKnowledgeGapStatus(value);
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

    public static bool operator ==(ReceptionKnowledgeGapStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionKnowledgeGapStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionKnowledgeGapStatus value) => value.Value;

    public static explicit operator ReceptionKnowledgeGapStatus(string value) => new(value);

    internal class ReceptionKnowledgeGapStatusSerializer
        : JsonConverter<ReceptionKnowledgeGapStatus>
    {
        public override ReceptionKnowledgeGapStatus Read(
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
            return new ReceptionKnowledgeGapStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionKnowledgeGapStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionKnowledgeGapStatus ReadAsPropertyName(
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
            return new ReceptionKnowledgeGapStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionKnowledgeGapStatus value,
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

        public const string Answered = "answered";

        public const string Dismissed = "dismissed";
    }
}
