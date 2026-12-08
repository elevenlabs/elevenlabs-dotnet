using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(GetConversationDetailsParamsSmbToolType.GetConversationDetailsParamsSmbToolTypeSerializer)
)]
[Serializable]
public readonly record struct GetConversationDetailsParamsSmbToolType : IStringEnum
{
    public static readonly GetConversationDetailsParamsSmbToolType GetConversationDetails = new(
        Values.GetConversationDetails
    );

    public GetConversationDetailsParamsSmbToolType(string value)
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
    public static GetConversationDetailsParamsSmbToolType FromCustom(string value)
    {
        return new GetConversationDetailsParamsSmbToolType(value);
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

    public static bool operator ==(GetConversationDetailsParamsSmbToolType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(GetConversationDetailsParamsSmbToolType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(GetConversationDetailsParamsSmbToolType value) =>
        value.Value;

    public static explicit operator GetConversationDetailsParamsSmbToolType(string value) =>
        new(value);

    internal class GetConversationDetailsParamsSmbToolTypeSerializer
        : JsonConverter<GetConversationDetailsParamsSmbToolType>
    {
        public override GetConversationDetailsParamsSmbToolType Read(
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
            return new GetConversationDetailsParamsSmbToolType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetConversationDetailsParamsSmbToolType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override GetConversationDetailsParamsSmbToolType ReadAsPropertyName(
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
            return new GetConversationDetailsParamsSmbToolType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetConversationDetailsParamsSmbToolType value,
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
        public const string GetConversationDetails = "get_conversation_details";
    }
}
