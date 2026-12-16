using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(TicketEventThirdPartyAuthorResponseType.TicketEventThirdPartyAuthorResponseTypeSerializer)
)]
[Serializable]
public readonly record struct TicketEventThirdPartyAuthorResponseType : IStringEnum
{
    public static readonly TicketEventThirdPartyAuthorResponseType ThirdParty = new(
        Values.ThirdParty
    );

    public TicketEventThirdPartyAuthorResponseType(string value)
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
    public static TicketEventThirdPartyAuthorResponseType FromCustom(string value)
    {
        return new TicketEventThirdPartyAuthorResponseType(value);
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

    public static bool operator ==(TicketEventThirdPartyAuthorResponseType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(TicketEventThirdPartyAuthorResponseType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(TicketEventThirdPartyAuthorResponseType value) =>
        value.Value;

    public static explicit operator TicketEventThirdPartyAuthorResponseType(string value) =>
        new(value);

    internal class TicketEventThirdPartyAuthorResponseTypeSerializer
        : JsonConverter<TicketEventThirdPartyAuthorResponseType>
    {
        public override TicketEventThirdPartyAuthorResponseType Read(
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
            return new TicketEventThirdPartyAuthorResponseType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TicketEventThirdPartyAuthorResponseType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override TicketEventThirdPartyAuthorResponseType ReadAsPropertyName(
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
            return new TicketEventThirdPartyAuthorResponseType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TicketEventThirdPartyAuthorResponseType value,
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
        public const string ThirdParty = "third_party";
    }
}
