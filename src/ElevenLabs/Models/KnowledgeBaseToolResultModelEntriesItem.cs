// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(KnowledgeBaseToolResultModelEntriesItem.JsonConverter))]
[Serializable]
public record KnowledgeBaseToolResultModelEntriesItem
{
    internal KnowledgeBaseToolResultModelEntriesItem(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of KnowledgeBaseToolResultModelEntriesItem with <see cref="KnowledgeBaseToolResultModelEntriesItem.Chunk"/>.
    /// </summary>
    public KnowledgeBaseToolResultModelEntriesItem(
        KnowledgeBaseToolResultModelEntriesItem.Chunk value
    )
    {
        Type = "chunk";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of KnowledgeBaseToolResultModelEntriesItem with <see cref="KnowledgeBaseToolResultModelEntriesItem.Document"/>.
    /// </summary>
    public KnowledgeBaseToolResultModelEntriesItem(
        KnowledgeBaseToolResultModelEntriesItem.Document value
    )
    {
        Type = "document";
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
    /// Returns true if <see cref="Type"/> is "chunk"
    /// </summary>
    public bool IsChunk => Type == "chunk";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "document"
    /// </summary>
    public bool IsDocument => Type == "document";

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.KnowledgeBaseChunkEntry"/> if <see cref="Type"/> is 'chunk', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'chunk'.</exception>
    public global::ElevenLabs.KnowledgeBaseChunkEntry AsChunk() =>
        IsChunk
            ? (global::ElevenLabs.KnowledgeBaseChunkEntry)Value!
            : throw new global::System.Exception(
                "KnowledgeBaseToolResultModelEntriesItem.Type is not 'chunk'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.KnowledgeBaseDocumentEntry"/> if <see cref="Type"/> is 'document', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'document'.</exception>
    public global::ElevenLabs.KnowledgeBaseDocumentEntry AsDocument() =>
        IsDocument
            ? (global::ElevenLabs.KnowledgeBaseDocumentEntry)Value!
            : throw new global::System.Exception(
                "KnowledgeBaseToolResultModelEntriesItem.Type is not 'document'"
            );

    public T Match<T>(
        Func<global::ElevenLabs.KnowledgeBaseChunkEntry, T> onChunk,
        Func<global::ElevenLabs.KnowledgeBaseDocumentEntry, T> onDocument,
        Func<string, object?, T> onUnknown_
    )
    {
        return Type switch
        {
            "chunk" => onChunk(AsChunk()),
            "document" => onDocument(AsDocument()),
            _ => onUnknown_(Type, Value),
        };
    }

    public void Visit(
        Action<global::ElevenLabs.KnowledgeBaseChunkEntry> onChunk,
        Action<global::ElevenLabs.KnowledgeBaseDocumentEntry> onDocument,
        Action<string, object?> onUnknown_
    )
    {
        switch (Type)
        {
            case "chunk":
                onChunk(AsChunk());
                break;
            case "document":
                onDocument(AsDocument());
                break;
            default:
                onUnknown_(Type, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.KnowledgeBaseChunkEntry"/> and returns true if successful.
    /// </summary>
    public bool TryAsChunk(out global::ElevenLabs.KnowledgeBaseChunkEntry? value)
    {
        if (Type == "chunk")
        {
            value = (global::ElevenLabs.KnowledgeBaseChunkEntry)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.KnowledgeBaseDocumentEntry"/> and returns true if successful.
    /// </summary>
    public bool TryAsDocument(out global::ElevenLabs.KnowledgeBaseDocumentEntry? value)
    {
        if (Type == "document")
        {
            value = (global::ElevenLabs.KnowledgeBaseDocumentEntry)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator KnowledgeBaseToolResultModelEntriesItem(
        KnowledgeBaseToolResultModelEntriesItem.Chunk value
    ) => new(value);

    public static implicit operator KnowledgeBaseToolResultModelEntriesItem(
        KnowledgeBaseToolResultModelEntriesItem.Document value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<KnowledgeBaseToolResultModelEntriesItem>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(KnowledgeBaseToolResultModelEntriesItem).IsAssignableFrom(typeToConvert);

        public override KnowledgeBaseToolResultModelEntriesItem Read(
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
                "chunk" => json.Deserialize<global::ElevenLabs.KnowledgeBaseChunkEntry?>(options)
                    ?? throw new JsonException(
                        "Failed to deserialize global::ElevenLabs.KnowledgeBaseChunkEntry"
                    ),
                "document" => json.Deserialize<global::ElevenLabs.KnowledgeBaseDocumentEntry?>(
                    options
                )
                    ?? throw new JsonException(
                        "Failed to deserialize global::ElevenLabs.KnowledgeBaseDocumentEntry"
                    ),
                _ => json.Deserialize<object?>(options),
            };
            return new KnowledgeBaseToolResultModelEntriesItem(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            KnowledgeBaseToolResultModelEntriesItem value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Type switch
                {
                    "chunk" => JsonSerializer.SerializeToNode(value.Value, options),
                    "document" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["type"] = value.Type;
            json.WriteTo(writer, options);
        }

        public override KnowledgeBaseToolResultModelEntriesItem ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new KnowledgeBaseToolResultModelEntriesItem(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            KnowledgeBaseToolResultModelEntriesItem value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Type);
        }
    }

    /// <summary>
    /// Discriminated union type for chunk
    /// </summary>
    [Serializable]
    public struct Chunk
    {
        public Chunk(global::ElevenLabs.KnowledgeBaseChunkEntry value)
        {
            Value = value;
        }

        internal global::ElevenLabs.KnowledgeBaseChunkEntry Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator KnowledgeBaseToolResultModelEntriesItem.Chunk(
            global::ElevenLabs.KnowledgeBaseChunkEntry value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for document
    /// </summary>
    [Serializable]
    public struct Document
    {
        public Document(global::ElevenLabs.KnowledgeBaseDocumentEntry value)
        {
            Value = value;
        }

        internal global::ElevenLabs.KnowledgeBaseDocumentEntry Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator KnowledgeBaseToolResultModelEntriesItem.Document(
            global::ElevenLabs.KnowledgeBaseDocumentEntry value
        ) => new(value);
    }
}
