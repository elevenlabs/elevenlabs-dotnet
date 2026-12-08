using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(ListKnowledgeGapsParamsSmbToolType.ListKnowledgeGapsParamsSmbToolTypeSerializer)
)]
[Serializable]
public readonly record struct ListKnowledgeGapsParamsSmbToolType : IStringEnum
{
    public static readonly ListKnowledgeGapsParamsSmbToolType ListKnowledgeGaps = new(
        Values.ListKnowledgeGaps
    );

    public ListKnowledgeGapsParamsSmbToolType(string value)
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
    public static ListKnowledgeGapsParamsSmbToolType FromCustom(string value)
    {
        return new ListKnowledgeGapsParamsSmbToolType(value);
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

    public static bool operator ==(ListKnowledgeGapsParamsSmbToolType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListKnowledgeGapsParamsSmbToolType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListKnowledgeGapsParamsSmbToolType value) => value.Value;

    public static explicit operator ListKnowledgeGapsParamsSmbToolType(string value) => new(value);

    internal class ListKnowledgeGapsParamsSmbToolTypeSerializer
        : JsonConverter<ListKnowledgeGapsParamsSmbToolType>
    {
        public override ListKnowledgeGapsParamsSmbToolType Read(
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
            return new ListKnowledgeGapsParamsSmbToolType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListKnowledgeGapsParamsSmbToolType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListKnowledgeGapsParamsSmbToolType ReadAsPropertyName(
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
            return new ListKnowledgeGapsParamsSmbToolType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListKnowledgeGapsParamsSmbToolType value,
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
        public const string ListKnowledgeGaps = "list_knowledge_gaps";
    }
}
