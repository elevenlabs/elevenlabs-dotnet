using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolSuccessModelOutputResultType.UpdateStateToolSuccessModelOutputResultTypeSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolSuccessModelOutputResultType : IStringEnum
{
    public static readonly UpdateStateToolSuccessModelOutputResultType UpdateStateSuccess = new(
        Values.UpdateStateSuccess
    );

    public UpdateStateToolSuccessModelOutputResultType(string value)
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
    public static UpdateStateToolSuccessModelOutputResultType FromCustom(string value)
    {
        return new UpdateStateToolSuccessModelOutputResultType(value);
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
        UpdateStateToolSuccessModelOutputResultType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        UpdateStateToolSuccessModelOutputResultType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolSuccessModelOutputResultType value) =>
        value.Value;

    public static explicit operator UpdateStateToolSuccessModelOutputResultType(string value) =>
        new(value);

    internal class UpdateStateToolSuccessModelOutputResultTypeSerializer
        : JsonConverter<UpdateStateToolSuccessModelOutputResultType>
    {
        public override UpdateStateToolSuccessModelOutputResultType Read(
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
            return new UpdateStateToolSuccessModelOutputResultType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolSuccessModelOutputResultType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolSuccessModelOutputResultType ReadAsPropertyName(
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
            return new UpdateStateToolSuccessModelOutputResultType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolSuccessModelOutputResultType value,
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
        public const string UpdateStateSuccess = "update_state_success";
    }
}
