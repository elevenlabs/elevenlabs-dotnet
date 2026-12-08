using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(BulkOperationStatus.BulkOperationStatusSerializer))]
[Serializable]
public readonly record struct BulkOperationStatus : IStringEnum
{
    public static readonly BulkOperationStatus Pending = new(Values.Pending);

    public static readonly BulkOperationStatus Running = new(Values.Running);

    public static readonly BulkOperationStatus Completed = new(Values.Completed);

    public static readonly BulkOperationStatus CompletedWithErrors = new(
        Values.CompletedWithErrors
    );

    public static readonly BulkOperationStatus Failed = new(Values.Failed);

    public BulkOperationStatus(string value)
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
    public static BulkOperationStatus FromCustom(string value)
    {
        return new BulkOperationStatus(value);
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

    public static bool operator ==(BulkOperationStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BulkOperationStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BulkOperationStatus value) => value.Value;

    public static explicit operator BulkOperationStatus(string value) => new(value);

    internal class BulkOperationStatusSerializer : JsonConverter<BulkOperationStatus>
    {
        public override BulkOperationStatus Read(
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
            return new BulkOperationStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkOperationStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkOperationStatus ReadAsPropertyName(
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
            return new BulkOperationStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkOperationStatus value,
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
        public const string Pending = "pending";

        public const string Running = "running";

        public const string Completed = "completed";

        public const string CompletedWithErrors = "completed_with_errors";

        public const string Failed = "failed";
    }
}
