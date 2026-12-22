using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(
    typeof(ConversationGroupSharingSummaryEveryoneRole.ConversationGroupSharingSummaryEveryoneRoleSerializer)
)]
[Serializable]
public readonly record struct ConversationGroupSharingSummaryEveryoneRole : IStringEnum
{
    public static readonly ConversationGroupSharingSummaryEveryoneRole Admin = new(Values.Admin);

    public static readonly ConversationGroupSharingSummaryEveryoneRole Editor = new(Values.Editor);

    public static readonly ConversationGroupSharingSummaryEveryoneRole Commenter = new(
        Values.Commenter
    );

    public static readonly ConversationGroupSharingSummaryEveryoneRole Viewer = new(Values.Viewer);

    public ConversationGroupSharingSummaryEveryoneRole(string value)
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
    public static ConversationGroupSharingSummaryEveryoneRole FromCustom(string value)
    {
        return new ConversationGroupSharingSummaryEveryoneRole(value);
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
        ConversationGroupSharingSummaryEveryoneRole value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ConversationGroupSharingSummaryEveryoneRole value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ConversationGroupSharingSummaryEveryoneRole value) =>
        value.Value;

    public static explicit operator ConversationGroupSharingSummaryEveryoneRole(string value) =>
        new(value);

    internal class ConversationGroupSharingSummaryEveryoneRoleSerializer
        : JsonConverter<ConversationGroupSharingSummaryEveryoneRole>
    {
        public override ConversationGroupSharingSummaryEveryoneRole Read(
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
            return new ConversationGroupSharingSummaryEveryoneRole(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConversationGroupSharingSummaryEveryoneRole value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ConversationGroupSharingSummaryEveryoneRole ReadAsPropertyName(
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
            return new ConversationGroupSharingSummaryEveryoneRole(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConversationGroupSharingSummaryEveryoneRole value,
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
        public const string Admin = "admin";

        public const string Editor = "editor";

        public const string Commenter = "commenter";

        public const string Viewer = "viewer";
    }
}
