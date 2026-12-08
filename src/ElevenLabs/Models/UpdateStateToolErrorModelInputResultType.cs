using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolErrorModelInputResultType.UpdateStateToolErrorModelInputResultTypeSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolErrorModelInputResultType : IStringEnum
{
    public static readonly UpdateStateToolErrorModelInputResultType UpdateStateError = new(
        Values.UpdateStateError
    );

    public UpdateStateToolErrorModelInputResultType(string value)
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
    public static UpdateStateToolErrorModelInputResultType FromCustom(string value)
    {
        return new UpdateStateToolErrorModelInputResultType(value);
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

    public static bool operator ==(
        UpdateStateToolErrorModelInputResultType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        UpdateStateToolErrorModelInputResultType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolErrorModelInputResultType value) =>
        value.Value;

    public static explicit operator UpdateStateToolErrorModelInputResultType(string value) =>
        new(value);

    internal class UpdateStateToolErrorModelInputResultTypeSerializer
        : JsonConverter<UpdateStateToolErrorModelInputResultType>
    {
        public override UpdateStateToolErrorModelInputResultType Read(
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
            return new UpdateStateToolErrorModelInputResultType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelInputResultType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolErrorModelInputResultType ReadAsPropertyName(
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
            return new UpdateStateToolErrorModelInputResultType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolErrorModelInputResultType value,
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
        public const string UpdateStateError = "update_state_error";
    }
}
