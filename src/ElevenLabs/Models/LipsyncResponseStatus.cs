using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>`preparing` while the media is fetched and prepared, `queued` while it waits for a lipsync worker, `processing` while it is lipsynced, `completed` once the lipsynced video is ready, `rejected` when the source can't be lipsynced (too long, no audio, unreadable), or `failed`.</summary>
[JsonConverter(typeof(LipsyncResponseStatus.LipsyncResponseStatusSerializer))]
[Serializable]
public readonly record struct LipsyncResponseStatus : IStringEnum
{
    public static readonly LipsyncResponseStatus Preparing = new(Values.Preparing);

    public static readonly LipsyncResponseStatus Queued = new(Values.Queued);

    public static readonly LipsyncResponseStatus Processing = new(Values.Processing);

    public static readonly LipsyncResponseStatus Completed = new(Values.Completed);

    public static readonly LipsyncResponseStatus Failed = new(Values.Failed);

    public static readonly LipsyncResponseStatus Rejected = new(Values.Rejected);

    public LipsyncResponseStatus(string value)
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
    public static LipsyncResponseStatus FromCustom(string value)
    {
        return new LipsyncResponseStatus(value);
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

    public static bool operator ==(LipsyncResponseStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(LipsyncResponseStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(LipsyncResponseStatus value) => value.Value;

    public static explicit operator LipsyncResponseStatus(string value) => new(value);

    internal class LipsyncResponseStatusSerializer : JsonConverter<LipsyncResponseStatus>
    {
        public override LipsyncResponseStatus Read(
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
            return new LipsyncResponseStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            LipsyncResponseStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override LipsyncResponseStatus ReadAsPropertyName(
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
            return new LipsyncResponseStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            LipsyncResponseStatus value,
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
        public const string Preparing = "preparing";

        public const string Queued = "queued";

        public const string Processing = "processing";

        public const string Completed = "completed";

        public const string Failed = "failed";

        public const string Rejected = "rejected";
    }
}
