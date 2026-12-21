using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(LibraryVoiceResponseAddBlockedReason.LibraryVoiceResponseAddBlockedReasonSerializer)
)]
[Serializable]
public readonly record struct LibraryVoiceResponseAddBlockedReason : IStringEnum
{
    public static readonly LibraryVoiceResponseAddBlockedReason CustomRatesDisabledByWorkspace =
        new(Values.CustomRatesDisabledByWorkspace);

    public LibraryVoiceResponseAddBlockedReason(string value)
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
    public static LibraryVoiceResponseAddBlockedReason FromCustom(string value)
    {
        return new LibraryVoiceResponseAddBlockedReason(value);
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

    public static bool operator ==(LibraryVoiceResponseAddBlockedReason value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(LibraryVoiceResponseAddBlockedReason value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(LibraryVoiceResponseAddBlockedReason value) =>
        value.Value;

    public static explicit operator LibraryVoiceResponseAddBlockedReason(string value) =>
        new(value);

    internal class LibraryVoiceResponseAddBlockedReasonSerializer
        : JsonConverter<LibraryVoiceResponseAddBlockedReason>
    {
        public override LibraryVoiceResponseAddBlockedReason Read(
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
            return new LibraryVoiceResponseAddBlockedReason(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            LibraryVoiceResponseAddBlockedReason value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override LibraryVoiceResponseAddBlockedReason ReadAsPropertyName(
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
            return new LibraryVoiceResponseAddBlockedReason(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            LibraryVoiceResponseAddBlockedReason value,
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
        public const string CustomRatesDisabledByWorkspace = "custom_rates_disabled_by_workspace";
    }
}
