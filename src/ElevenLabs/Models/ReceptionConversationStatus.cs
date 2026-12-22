using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(ReceptionConversationStatus.ReceptionConversationStatusSerializer))]
[Serializable]
public readonly record struct ReceptionConversationStatus : IStringEnum
{
    public static readonly ReceptionConversationStatus Initiated = new(Values.Initiated);

    public static readonly ReceptionConversationStatus InProgress = new(Values.InProgress);

    public static readonly ReceptionConversationStatus Processing = new(Values.Processing);

    public static readonly ReceptionConversationStatus Done = new(Values.Done);

    public static readonly ReceptionConversationStatus Failed = new(Values.Failed);

    public ReceptionConversationStatus(string value)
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
    public static ReceptionConversationStatus FromCustom(string value)
    {
        return new ReceptionConversationStatus(value);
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

    public static bool operator ==(ReceptionConversationStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionConversationStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionConversationStatus value) => value.Value;

    public static explicit operator ReceptionConversationStatus(string value) => new(value);

    internal class ReceptionConversationStatusSerializer
        : JsonConverter<ReceptionConversationStatus>
    {
        public override ReceptionConversationStatus Read(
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
            return new ReceptionConversationStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionConversationStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionConversationStatus ReadAsPropertyName(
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
            return new ReceptionConversationStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionConversationStatus value,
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
        public const string Initiated = "initiated";

        public const string InProgress = "in-progress";

        public const string Processing = "processing";

        public const string Done = "done";

        public const string Failed = "failed";
    }
}
