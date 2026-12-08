using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(BulkRowStatus.BulkRowStatusSerializer))]
[Serializable]
public readonly record struct BulkRowStatus : IStringEnum
{
    public static readonly BulkRowStatus Pending = new(Values.Pending);

    public static readonly BulkRowStatus Running = new(Values.Running);

    public static readonly BulkRowStatus Succeeded = new(Values.Succeeded);

    public static readonly BulkRowStatus Failed = new(Values.Failed);

    public BulkRowStatus(string value)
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
    public static BulkRowStatus FromCustom(string value)
    {
        return new BulkRowStatus(value);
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

    public static bool operator ==(BulkRowStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BulkRowStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BulkRowStatus value) => value.Value;

    public static explicit operator BulkRowStatus(string value) => new(value);

    internal class BulkRowStatusSerializer : JsonConverter<BulkRowStatus>
    {
        public override BulkRowStatus Read(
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
            return new BulkRowStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BulkRowStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BulkRowStatus ReadAsPropertyName(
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
            return new BulkRowStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BulkRowStatus value,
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

        public const string Succeeded = "succeeded";

        public const string Failed = "failed";
    }
}
