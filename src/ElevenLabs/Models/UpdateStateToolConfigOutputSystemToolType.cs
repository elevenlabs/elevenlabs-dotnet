using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(UpdateStateToolConfigOutputSystemToolType.UpdateStateToolConfigOutputSystemToolTypeSerializer)
)]
[Serializable]
public readonly record struct UpdateStateToolConfigOutputSystemToolType : IStringEnum
{
    public static readonly UpdateStateToolConfigOutputSystemToolType UpdateState = new(
        Values.UpdateState
    );

    public UpdateStateToolConfigOutputSystemToolType(string value)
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
    public static UpdateStateToolConfigOutputSystemToolType FromCustom(string value)
    {
        return new UpdateStateToolConfigOutputSystemToolType(value);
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
        UpdateStateToolConfigOutputSystemToolType value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        UpdateStateToolConfigOutputSystemToolType value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(UpdateStateToolConfigOutputSystemToolType value) =>
        value.Value;

    public static explicit operator UpdateStateToolConfigOutputSystemToolType(string value) =>
        new(value);

    internal class UpdateStateToolConfigOutputSystemToolTypeSerializer
        : JsonConverter<UpdateStateToolConfigOutputSystemToolType>
    {
        public override UpdateStateToolConfigOutputSystemToolType Read(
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
            return new UpdateStateToolConfigOutputSystemToolType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateStateToolConfigOutputSystemToolType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override UpdateStateToolConfigOutputSystemToolType ReadAsPropertyName(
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
            return new UpdateStateToolConfigOutputSystemToolType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateStateToolConfigOutputSystemToolType value,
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
        public const string UpdateState = "update_state";
    }
}
