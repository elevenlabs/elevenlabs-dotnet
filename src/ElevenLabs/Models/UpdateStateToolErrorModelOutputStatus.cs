using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolErrorModelOutputStatus.UpdateStateToolErrorModelOutputStatusSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolErrorModelOutputStatus : IStringEnum
{
    public static readonly UpdateStateToolErrorModelOutputStatus Error = new(Values.Error);

    public UpdateStateToolErrorModelOutputStatus(string value)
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
    public static UpdateStateToolErrorModelOutputStatus FromCustom(string value)
    {
        return new UpdateStateToolErrorModelOutputStatus(value);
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

    public static bool operator ==(UpdateStateToolErrorModelOutputStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateStateToolErrorModelOutputStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolErrorModelOutputStatus value) =>
        value.Value;

    public static explicit operator UpdateStateToolErrorModelOutputStatus(string value) =>
        new(value);

    internal class UpdateStateToolErrorModelOutputStatusSerializer
        : JsonConverter<UpdateStateToolErrorModelOutputStatus>
    {
        public override UpdateStateToolErrorModelOutputStatus Read(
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
            return new UpdateStateToolErrorModelOutputStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelOutputStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolErrorModelOutputStatus ReadAsPropertyName(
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
            return new UpdateStateToolErrorModelOutputStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelOutputStatus value,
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
        public const string Error = "error";
    }
}
