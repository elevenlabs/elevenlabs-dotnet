using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

/// <summary>Authentication scheme the Speech Engine server used to verify the inbound WebSocket upgrade ('ml-dsa-44', 'hs256', or 'none').</summary>
[JsonConverter(typeof(InitAckAuthScheme.InitAckAuthSchemeSerializer))]
[Serializable]
public readonly record struct InitAckAuthScheme : IStringEnum
{
    public static readonly InitAckAuthScheme MlDsa44 = new(Values.MlDsa44);

    public static readonly InitAckAuthScheme Hs256 = new(Values.Hs256);

    public static readonly InitAckAuthScheme None = new(Values.None);

    public InitAckAuthScheme(string value)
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
    public static InitAckAuthScheme FromCustom(string value)
    {
        return new InitAckAuthScheme(value);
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

    public static bool operator ==(InitAckAuthScheme value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(InitAckAuthScheme value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(InitAckAuthScheme value) => value.Value;

    public static explicit operator InitAckAuthScheme(string value) => new(value);

    internal class InitAckAuthSchemeSerializer : JsonConverter<InitAckAuthScheme>
    {
        public override InitAckAuthScheme Read(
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
            return new InitAckAuthScheme(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            InitAckAuthScheme value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override InitAckAuthScheme ReadAsPropertyName(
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
            return new InitAckAuthScheme(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            InitAckAuthScheme value,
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
        public const string MlDsa44 = "ml-dsa-44";

        public const string Hs256 = "hs256";

        public const string None = "none";
    }
}
