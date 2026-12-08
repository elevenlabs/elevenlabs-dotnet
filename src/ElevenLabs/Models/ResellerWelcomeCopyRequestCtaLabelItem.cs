// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace ElevenLabs.Reception;

[JsonConverter(typeof(ResellerWelcomeCopyRequestCtaLabelItem.JsonConverter))]
[Serializable]
public record ResellerWelcomeCopyRequestCtaLabelItem
{
    internal ResellerWelcomeCopyRequestCtaLabelItem(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of ResellerWelcomeCopyRequestCtaLabelItem with <see cref="ResellerWelcomeCopyRequestCtaLabelItem.Placeholder"/>.
    /// </summary>
    public ResellerWelcomeCopyRequestCtaLabelItem(
        ResellerWelcomeCopyRequestCtaLabelItem.Placeholder value
    )
    {
        Type = "placeholder";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ResellerWelcomeCopyRequestCtaLabelItem with <see cref="ResellerWelcomeCopyRequestCtaLabelItem.Text"/>.
    /// </summary>
    public ResellerWelcomeCopyRequestCtaLabelItem(ResellerWelcomeCopyRequestCtaLabelItem.Text value)
    {
        Type = "text";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Type"/> is "placeholder"
    /// </summary>
    public bool IsPlaceholder => Type == "placeholder";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "text"
    /// </summary>
    public bool IsText => Type == "text";

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.PlaceholderBlock"/> if <see cref="Type"/> is 'placeholder', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'placeholder'.</exception>
    public global::ElevenLabs.PlaceholderBlock AsPlaceholder() =>
        IsPlaceholder
            ? (global::ElevenLabs.PlaceholderBlock)Value!
            : throw new global::System.Exception(
                "ResellerWelcomeCopyRequestCtaLabelItem.Type is not 'placeholder'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.TextBlock"/> if <see cref="Type"/> is 'text', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'text'.</exception>
    public global::ElevenLabs.TextBlock AsText() =>
        IsText
            ? (global::ElevenLabs.TextBlock)Value!
            : throw new global::System.Exception(
                "ResellerWelcomeCopyRequestCtaLabelItem.Type is not 'text'"
            );

    public T Match<T>(
        Func<global::ElevenLabs.PlaceholderBlock, T> onPlaceholder,
        Func<global::ElevenLabs.TextBlock, T> onText,
        Func<string, object?, T> onUnknown_
    )
    {
        return Type switch
        {
            "placeholder" => onPlaceholder(AsPlaceholder()),
            "text" => onText(AsText()),
            _ => onUnknown_(Type, Value),
        };
    }

    public void Visit(
        Action<global::ElevenLabs.PlaceholderBlock> onPlaceholder,
        Action<global::ElevenLabs.TextBlock> onText,
        Action<string, object?> onUnknown_
    )
    {
        switch (Type)
        {
            case "placeholder":
                onPlaceholder(AsPlaceholder());
                break;
            case "text":
                onText(AsText());
                break;
            default:
                onUnknown_(Type, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.PlaceholderBlock"/> and returns true if successful.
    /// </summary>
    public bool TryAsPlaceholder(out global::ElevenLabs.PlaceholderBlock? value)
    {
        if (Type == "placeholder")
        {
            value = (global::ElevenLabs.PlaceholderBlock)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.TextBlock"/> and returns true if successful.
    /// </summary>
    public bool TryAsText(out global::ElevenLabs.TextBlock? value)
    {
        if (Type == "text")
        {
            value = (global::ElevenLabs.TextBlock)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator ResellerWelcomeCopyRequestCtaLabelItem(
        ResellerWelcomeCopyRequestCtaLabelItem.Placeholder value
    ) => new(value);

    public static implicit operator ResellerWelcomeCopyRequestCtaLabelItem(
        ResellerWelcomeCopyRequestCtaLabelItem.Text value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<ResellerWelcomeCopyRequestCtaLabelItem>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(ResellerWelcomeCopyRequestCtaLabelItem).IsAssignableFrom(typeToConvert);

        public override ResellerWelcomeCopyRequestCtaLabelItem Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("type", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'type'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'type' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'type' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'type' is null");

            var value = discriminator switch
            {
                "placeholder" => json.Deserialize<global::ElevenLabs.PlaceholderBlock?>(options)
                    ?? throw new JsonException(
                        "Failed to deserialize global::ElevenLabs.PlaceholderBlock"
                    ),
                "text" => json.Deserialize<global::ElevenLabs.TextBlock?>(options)
                    ?? throw new JsonException(
                        "Failed to deserialize global::ElevenLabs.TextBlock"
                    ),
                _ => json.Deserialize<object?>(options),
            };
            return new ResellerWelcomeCopyRequestCtaLabelItem(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ResellerWelcomeCopyRequestCtaLabelItem value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Type switch
                {
                    "placeholder" => JsonSerializer.SerializeToNode(value.Value, options),
                    "text" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["type"] = value.Type;
            json.WriteTo(writer, options);
        }

        public override ResellerWelcomeCopyRequestCtaLabelItem ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new ResellerWelcomeCopyRequestCtaLabelItem(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ResellerWelcomeCopyRequestCtaLabelItem value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Type);
        }
    }

    /// <summary>
    /// Discriminated union type for placeholder
    /// </summary>
    [Serializable]
    public struct Placeholder
    {
        public Placeholder(global::ElevenLabs.PlaceholderBlock value)
        {
            Value = value;
        }

        internal global::ElevenLabs.PlaceholderBlock Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ResellerWelcomeCopyRequestCtaLabelItem.Placeholder(
            global::ElevenLabs.PlaceholderBlock value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for text
    /// </summary>
    [Serializable]
    public struct Text
    {
        public Text(global::ElevenLabs.TextBlock value)
        {
            Value = value;
        }

        internal global::ElevenLabs.TextBlock Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ResellerWelcomeCopyRequestCtaLabelItem.Text(
            global::ElevenLabs.TextBlock value
        ) => new(value);
    }
}
