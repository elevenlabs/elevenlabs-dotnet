// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(SendAudioChunk.JsonConverter))]
[Serializable]
public class SendAudioChunk
{
    private SendAudioChunk(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Type discriminator
    /// </summary>
    [JsonIgnore]
    public string Type { get; internal set; }

    /// <summary>
    /// Union value
    /// </summary>
    [JsonIgnore]
    public object? Value { get; internal set; }

    /// <summary>
    /// Create a SendAudioChunk from a InputAudioChunk value.
    /// </summary>
    public static SendAudioChunk FromInputAudioChunk(global::ElevenLabs.InputAudioChunk value) =>
        new("inputAudioChunk", value);

    /// <summary>
    /// Create a SendAudioChunk from a UpdateKeyterms value.
    /// </summary>
    public static SendAudioChunk FromUpdateKeyterms(global::ElevenLabs.UpdateKeyterms value) =>
        new("updateKeyterms", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "inputAudioChunk".
    /// </summary>
    public bool IsInputAudioChunk() => Type == "inputAudioChunk";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "updateKeyterms".
    /// </summary>
    public bool IsUpdateKeyterms() => Type == "updateKeyterms";

    /// <summary>
    /// Returns the value as a InputAudioChunk if <see cref="Type"/> is "inputAudioChunk", otherwise throws.
    /// </summary>
    /// <exception cref="ElevenLabsClientException">Thrown when <see cref="Type"/> is not 'inputAudioChunk'.</exception>
    public global::ElevenLabs.InputAudioChunk AsInputAudioChunk() =>
        IsInputAudioChunk()
            ? (global::ElevenLabs.InputAudioChunk)Value!
            : throw new ElevenLabsClientException("Union type is not 'inputAudioChunk'");

    /// <summary>
    /// Returns the value as a UpdateKeyterms if <see cref="Type"/> is "updateKeyterms", otherwise throws.
    /// </summary>
    /// <exception cref="ElevenLabsClientException">Thrown when <see cref="Type"/> is not 'updateKeyterms'.</exception>
    public global::ElevenLabs.UpdateKeyterms AsUpdateKeyterms() =>
        IsUpdateKeyterms()
            ? (global::ElevenLabs.UpdateKeyterms)Value!
            : throw new ElevenLabsClientException("Union type is not 'updateKeyterms'");

    /// <summary>
    /// Attempts to cast the value to a InputAudioChunk and returns true if successful.
    /// </summary>
    public bool TryGetInputAudioChunk(out global::ElevenLabs.InputAudioChunk? value)
    {
        if (Type == "inputAudioChunk")
        {
            value = (global::ElevenLabs.InputAudioChunk)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a UpdateKeyterms and returns true if successful.
    /// </summary>
    public bool TryGetUpdateKeyterms(out global::ElevenLabs.UpdateKeyterms? value)
    {
        if (Type == "updateKeyterms")
        {
            value = (global::ElevenLabs.UpdateKeyterms)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        global::System.Func<global::ElevenLabs.InputAudioChunk, T> onInputAudioChunk,
        global::System.Func<global::ElevenLabs.UpdateKeyterms, T> onUpdateKeyterms
    )
    {
        return Type switch
        {
            "inputAudioChunk" => onInputAudioChunk(AsInputAudioChunk()),
            "updateKeyterms" => onUpdateKeyterms(AsUpdateKeyterms()),
            _ => throw new ElevenLabsClientException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<global::ElevenLabs.InputAudioChunk> onInputAudioChunk,
        global::System.Action<global::ElevenLabs.UpdateKeyterms> onUpdateKeyterms
    )
    {
        switch (Type)
        {
            case "inputAudioChunk":
                onInputAudioChunk(AsInputAudioChunk());
                break;
            case "updateKeyterms":
                onUpdateKeyterms(AsUpdateKeyterms());
                break;
            default:
                throw new ElevenLabsClientException($"Unknown union type: {Type}");
        }
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = Type.GetHashCode();
            if (Value != null)
            {
                hashCode = (hashCode * 397) ^ Value.GetHashCode();
            }
            return hashCode;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not SendAudioChunk other)
            return false;
        if (Type != other.Type)
            return false;
        return System.Collections.Generic.EqualityComparer<object?>.Default.Equals(
            Value,
            other.Value
        );
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator SendAudioChunk(global::ElevenLabs.InputAudioChunk value) =>
        new("inputAudioChunk", value);

    public static implicit operator SendAudioChunk(global::ElevenLabs.UpdateKeyterms value) =>
        new("updateKeyterms", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<SendAudioChunk>
    {
        public override SendAudioChunk? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                // A payload carrying a member's literal decodes as that member or not at all.
                var matchedLiteral = false;

                if (HasLiteral(document, "message_type", "update_keyterms"))
                {
                    matchedLiteral = true;
                    try
                    {
                        var value = document.Deserialize(
                            typeof(global::ElevenLabs.UpdateKeyterms),
                            options
                        );
                        if (value != null)
                        {
                            return new SendAudioChunk("updateKeyterms", value);
                        }
                    }
                    catch (JsonException)
                    {
                        // Try the next member that pins the same literal.
                    }
                }

                if (matchedLiteral)
                {
                    throw new JsonException(
                        "Cannot deserialize JSON object into SendAudioChunk: it carries a member's literal but does not deserialize as that member"
                    );
                }

                var types = new (string Key, global::System.Type Type)[]
                {
                    ("inputAudioChunk", typeof(global::ElevenLabs.InputAudioChunk)),
                    ("updateKeyterms", typeof(global::ElevenLabs.UpdateKeyterms)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            return new SendAudioChunk(key, value);
                        }
                    }
                    catch (JsonException)
                    {
                        // Try the next candidate type.
                    }
                }
            }

            throw new JsonException(
                $"Cannot deserialize JSON token {reader.TokenType} into SendAudioChunk"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            SendAudioChunk value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override SendAudioChunk ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            SendAudioChunk result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SendAudioChunk value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }

        private static bool HasLiteral(JsonDocument document, string key, string expected)
        {
            if (!document.RootElement.TryGetProperty(key, out var property))
            {
                return false;
            }

            return property.ValueKind == JsonValueKind.String && property.GetString() == expected;
        }
    }
}
