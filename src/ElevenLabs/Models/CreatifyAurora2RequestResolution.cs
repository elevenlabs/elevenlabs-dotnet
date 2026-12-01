using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>The resolution of the output video.</summary>
[JsonConverter(typeof(CreatifyAurora2RequestResolution.CreatifyAurora2RequestResolutionSerializer))]
[Serializable]
public readonly record struct CreatifyAurora2RequestResolution : IStringEnum
{
    public static readonly CreatifyAurora2RequestResolution FourHundredEightyP = new(
        Values.FourHundredEightyP
    );

    public static readonly CreatifyAurora2RequestResolution SevenHundredTwentyP = new(
        Values.SevenHundredTwentyP
    );

    public static readonly CreatifyAurora2RequestResolution OneThousandEightyP = new(
        Values.OneThousandEightyP
    );

    public static readonly CreatifyAurora2RequestResolution TwoK = new(Values.TwoK);

    public CreatifyAurora2RequestResolution(string value)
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
    public static CreatifyAurora2RequestResolution FromCustom(string value)
    {
        return new CreatifyAurora2RequestResolution(value);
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

    public static bool operator ==(CreatifyAurora2RequestResolution value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CreatifyAurora2RequestResolution value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CreatifyAurora2RequestResolution value) => value.Value;

    public static explicit operator CreatifyAurora2RequestResolution(string value) => new(value);

    internal class CreatifyAurora2RequestResolutionSerializer
        : JsonConverter<CreatifyAurora2RequestResolution>
    {
        public override CreatifyAurora2RequestResolution Read(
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
            return new CreatifyAurora2RequestResolution(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreatifyAurora2RequestResolution value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CreatifyAurora2RequestResolution ReadAsPropertyName(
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
            return new CreatifyAurora2RequestResolution(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreatifyAurora2RequestResolution value,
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
        public const string FourHundredEightyP = "480p";

        public const string SevenHundredTwentyP = "720p";

        public const string OneThousandEightyP = "1080p";

        public const string TwoK = "2K";
    }
}
