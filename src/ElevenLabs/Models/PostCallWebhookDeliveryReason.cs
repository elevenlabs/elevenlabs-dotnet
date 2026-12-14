using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(PostCallWebhookDeliveryReason.PostCallWebhookDeliveryReasonSerializer))]
[Serializable]
public readonly record struct PostCallWebhookDeliveryReason : IStringEnum
{
    public static readonly PostCallWebhookDeliveryReason NotConfigured = new(Values.NotConfigured);

    public static readonly PostCallWebhookDeliveryReason WebhookDisabled = new(
        Values.WebhookDisabled
    );

    public static readonly PostCallWebhookDeliveryReason WebhookAutoDisabled = new(
        Values.WebhookAutoDisabled
    );

    public static readonly PostCallWebhookDeliveryReason WebhookNotFound = new(
        Values.WebhookNotFound
    );

    public static readonly PostCallWebhookDeliveryReason ConfigurationError = new(
        Values.ConfigurationError
    );

    public static readonly PostCallWebhookDeliveryReason RedactionFailed = new(
        Values.RedactionFailed
    );

    public static readonly PostCallWebhookDeliveryReason PersistentSession = new(
        Values.PersistentSession
    );

    public static readonly PostCallWebhookDeliveryReason NoAudio = new(Values.NoAudio);

    public static readonly PostCallWebhookDeliveryReason InternalError = new(Values.InternalError);

    public static readonly PostCallWebhookDeliveryReason Timeout = new(Values.Timeout);

    public static readonly PostCallWebhookDeliveryReason ConnectionError = new(
        Values.ConnectionError
    );

    public static readonly PostCallWebhookDeliveryReason HttpError = new(Values.HttpError);

    public static readonly PostCallWebhookDeliveryReason RetryQueueFull = new(
        Values.RetryQueueFull
    );

    public PostCallWebhookDeliveryReason(string value)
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
    public static PostCallWebhookDeliveryReason FromCustom(string value)
    {
        return new PostCallWebhookDeliveryReason(value);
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

    public static bool operator ==(PostCallWebhookDeliveryReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(PostCallWebhookDeliveryReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(PostCallWebhookDeliveryReason value) => value.Value;

    public static explicit operator PostCallWebhookDeliveryReason(string value) => new(value);

    internal class PostCallWebhookDeliveryReasonSerializer
        : JsonConverter<PostCallWebhookDeliveryReason>
    {
        public override PostCallWebhookDeliveryReason Read(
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
            return new PostCallWebhookDeliveryReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            PostCallWebhookDeliveryReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override PostCallWebhookDeliveryReason ReadAsPropertyName(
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
            return new PostCallWebhookDeliveryReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            PostCallWebhookDeliveryReason value,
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
        public const string NotConfigured = "not_configured";

        public const string WebhookDisabled = "webhook_disabled";

        public const string WebhookAutoDisabled = "webhook_auto_disabled";

        public const string WebhookNotFound = "webhook_not_found";

        public const string ConfigurationError = "configuration_error";

        public const string RedactionFailed = "redaction_failed";

        public const string PersistentSession = "persistent_session";

        public const string NoAudio = "no_audio";

        public const string InternalError = "internal_error";

        public const string Timeout = "timeout";

        public const string ConnectionError = "connection_error";

        public const string HttpError = "http_error";

        public const string RetryQueueFull = "retry_queue_full";
    }
}
