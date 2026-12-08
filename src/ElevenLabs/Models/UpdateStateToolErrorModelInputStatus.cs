using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolErrorModelInputStatus.UpdateStateToolErrorModelInputStatusSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolErrorModelInputStatus : IStringEnum
{
    public static readonly UpdateStateToolErrorModelInputStatus Error = new(Values.Error);

    public UpdateStateToolErrorModelInputStatus(string value)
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
    public static UpdateStateToolErrorModelInputStatus FromCustom(string value)
    {
        return new UpdateStateToolErrorModelInputStatus(value);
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

    public static bool operator ==(UpdateStateToolErrorModelInputStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(UpdateStateToolErrorModelInputStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolErrorModelInputStatus value) =>
        value.Value;

    public static explicit operator UpdateStateToolErrorModelInputStatus(string value) =>
        new(value);

    internal class UpdateStateToolErrorModelInputStatusSerializer
        : JsonConverter<UpdateStateToolErrorModelInputStatus>
    {
        public override UpdateStateToolErrorModelInputStatus Read(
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
            return new UpdateStateToolErrorModelInputStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelInputStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolErrorModelInputStatus ReadAsPropertyName(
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
            return new UpdateStateToolErrorModelInputStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelInputStatus value,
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
