using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The model to use for the generation.</summary>
[JsonConverter(typeof(CreatifyAurora2RequestModelId.CreatifyAurora2RequestModelIdSerializer))]
[Serializable]
public readonly record struct CreatifyAurora2RequestModelId : IStringEnum
{
    public static readonly CreatifyAurora2RequestModelId CreatifyAurora2 = new(
        Values.CreatifyAurora2
    );

    public CreatifyAurora2RequestModelId(string value)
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
    public static CreatifyAurora2RequestModelId FromCustom(string value)
    {
        return new CreatifyAurora2RequestModelId(value);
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

    public static bool operator ==(CreatifyAurora2RequestModelId value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreatifyAurora2RequestModelId value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreatifyAurora2RequestModelId value) => value.Value;

    public static explicit operator CreatifyAurora2RequestModelId(string value) => new(value);

    internal class CreatifyAurora2RequestModelIdSerializer
        : JsonConverter<CreatifyAurora2RequestModelId>
    {
        public override CreatifyAurora2RequestModelId Read(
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
            return new CreatifyAurora2RequestModelId(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreatifyAurora2RequestModelId value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreatifyAurora2RequestModelId ReadAsPropertyName(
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
            return new CreatifyAurora2RequestModelId(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreatifyAurora2RequestModelId value,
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
        public const string CreatifyAurora2 = "creatify-aurora-2";
    }
}
