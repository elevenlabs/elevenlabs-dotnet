using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolSuccessModelOutputStatus.UpdateStateToolSuccessModelOutputStatusSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolSuccessModelOutputStatus : IStringEnum
{
    public static readonly UpdateStateToolSuccessModelOutputStatus Success = new(Values.Success);

    public UpdateStateToolSuccessModelOutputStatus(string value)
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
    public static UpdateStateToolSuccessModelOutputStatus FromCustom(string value)
    {
        return new UpdateStateToolSuccessModelOutputStatus(value);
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

    public static bool operator ==(UpdateStateToolSuccessModelOutputStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateStateToolSuccessModelOutputStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolSuccessModelOutputStatus value) =>
        value.Value;

    public static explicit operator UpdateStateToolSuccessModelOutputStatus(string value) =>
        new(value);

    internal class UpdateStateToolSuccessModelOutputStatusSerializer
        : JsonConverter<UpdateStateToolSuccessModelOutputStatus>
    {
        public override UpdateStateToolSuccessModelOutputStatus Read(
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
            return new UpdateStateToolSuccessModelOutputStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolSuccessModelOutputStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolSuccessModelOutputStatus ReadAsPropertyName(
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
            return new UpdateStateToolSuccessModelOutputStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolSuccessModelOutputStatus value,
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
        public const string Success = "success";
    }
}
