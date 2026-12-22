using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(ReceptionConversationDetailStatus.ReceptionConversationDetailStatusSerializer)
)]
[Serializable]
public readonly record struct ReceptionConversationDetailStatus : IStringEnum
{
    public static readonly ReceptionConversationDetailStatus Initiated = new(Values.Initiated);

    public static readonly ReceptionConversationDetailStatus InProgress = new(Values.InProgress);

    public static readonly ReceptionConversationDetailStatus Processing = new(Values.Processing);

    public static readonly ReceptionConversationDetailStatus Done = new(Values.Done);

    public static readonly ReceptionConversationDetailStatus Failed = new(Values.Failed);

    public ReceptionConversationDetailStatus(string value)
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
    public static ReceptionConversationDetailStatus FromCustom(string value)
    {
        return new ReceptionConversationDetailStatus(value);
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

    public static bool operator ==(ReceptionConversationDetailStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ReceptionConversationDetailStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ReceptionConversationDetailStatus value) => value.Value;

    public static explicit operator ReceptionConversationDetailStatus(string value) => new(value);

    internal class ReceptionConversationDetailStatusSerializer
        : JsonConverter<ReceptionConversationDetailStatus>
    {
        public override ReceptionConversationDetailStatus Read(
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
            return new ReceptionConversationDetailStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ReceptionConversationDetailStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ReceptionConversationDetailStatus ReadAsPropertyName(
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
            return new ReceptionConversationDetailStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ReceptionConversationDetailStatus value,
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
