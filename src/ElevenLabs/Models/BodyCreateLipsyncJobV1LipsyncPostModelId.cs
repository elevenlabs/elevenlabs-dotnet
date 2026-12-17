using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Identifier of the lipsync model to use.</summary>
[JsonConverter(
    typeof(BodyCreateLipsyncJobV1LipsyncPostModelId.BodyCreateLipsyncJobV1LipsyncPostModelIdSerializer)
)]
[Serializable]
public readonly record struct BodyCreateLipsyncJobV1LipsyncPostModelId : IStringEnum
{
    public static readonly BodyCreateLipsyncJobV1LipsyncPostModelId ElevenLipsyncV1 = new(
        Values.ElevenLipsyncV1
    );

    public BodyCreateLipsyncJobV1LipsyncPostModelId(string value)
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
    public static BodyCreateLipsyncJobV1LipsyncPostModelId FromCustom(string value)
    {
        return new BodyCreateLipsyncJobV1LipsyncPostModelId(value);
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
        BodyCreateLipsyncJobV1LipsyncPostModelId value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        BodyCreateLipsyncJobV1LipsyncPostModelId value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(BodyCreateLipsyncJobV1LipsyncPostModelId value) =>
        value.Value;

    public static explicit operator BodyCreateLipsyncJobV1LipsyncPostModelId(string value) =>
        new(value);

    internal class BodyCreateLipsyncJobV1LipsyncPostModelIdSerializer
        : JsonConverter<BodyCreateLipsyncJobV1LipsyncPostModelId>
    {
        public override BodyCreateLipsyncJobV1LipsyncPostModelId Read(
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
            return new BodyCreateLipsyncJobV1LipsyncPostModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BodyCreateLipsyncJobV1LipsyncPostModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BodyCreateLipsyncJobV1LipsyncPostModelId ReadAsPropertyName(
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
            return new BodyCreateLipsyncJobV1LipsyncPostModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BodyCreateLipsyncJobV1LipsyncPostModelId value,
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
        public const string ElevenLipsyncV1 = "eleven_lipsync_v1";
    }
}
