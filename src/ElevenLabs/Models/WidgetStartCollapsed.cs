using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(WidgetStartCollapsed.WidgetStartCollapsedSerializer))]
[Serializable]
public readonly record struct WidgetStartCollapsed : IStringEnum
{
    public static readonly WidgetStartCollapsed Never = new(Values.Never);

    public static readonly WidgetStartCollapsed Mobile = new(Values.Mobile);

    public static readonly WidgetStartCollapsed Always = new(Values.Always);

    public WidgetStartCollapsed(string value)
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
    public static WidgetStartCollapsed FromCustom(string value)
    {
        return new WidgetStartCollapsed(value);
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

    public static bool operator ==(WidgetStartCollapsed value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(WidgetStartCollapsed value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(WidgetStartCollapsed value) => value.Value;

    public static explicit operator WidgetStartCollapsed(string value) => new(value);

    internal class WidgetStartCollapsedSerializer : JsonConverter<WidgetStartCollapsed>
    {
        public override WidgetStartCollapsed Read(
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
            return new WidgetStartCollapsed(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            WidgetStartCollapsed value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override WidgetStartCollapsed ReadAsPropertyName(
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
            return new WidgetStartCollapsed(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            WidgetStartCollapsed value,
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
        public const string Never = "never";

        public const string Mobile = "mobile";

        public const string Always = "always";
    }
}
