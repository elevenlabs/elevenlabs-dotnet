using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(typeof(ResellerWorkspaceSort.ResellerWorkspaceSortSerializer))]
[Serializable]
public readonly record struct ResellerWorkspaceSort : IStringEnum
{
    public static readonly ResellerWorkspaceSort Newest = new(Values.Newest);

    public static readonly ResellerWorkspaceSort Oldest = new(Values.Oldest);

    public static readonly ResellerWorkspaceSort Name = new(Values.Name);

    public ResellerWorkspaceSort(string value)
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
    public static ResellerWorkspaceSort FromCustom(string value)
    {
        return new ResellerWorkspaceSort(value);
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

    public static bool operator ==(ResellerWorkspaceSort value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ResellerWorkspaceSort value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ResellerWorkspaceSort value) => value.Value;

    public static explicit operator ResellerWorkspaceSort(string value) => new(value);

    internal class ResellerWorkspaceSortSerializer : JsonConverter<ResellerWorkspaceSort>
    {
        public override ResellerWorkspaceSort Read(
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
            return new ResellerWorkspaceSort(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResellerWorkspaceSort value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ResellerWorkspaceSort ReadAsPropertyName(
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
            return new ResellerWorkspaceSort(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResellerWorkspaceSort value,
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
        public const string Newest = "newest";

        public const string Oldest = "oldest";

        public const string Name = "name";
    }
}
