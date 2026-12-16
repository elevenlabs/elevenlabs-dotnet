// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(TicketSecondaryAssigneeChangedEventResponseAuthor.JsonConverter))]
[Serializable]
public record TicketSecondaryAssigneeChangedEventResponseAuthor
{
    internal TicketSecondaryAssigneeChangedEventResponseAuthor(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of TicketSecondaryAssigneeChangedEventResponseAuthor with <see cref="TicketSecondaryAssigneeChangedEventResponseAuthor.AiAgent"/>.
    /// </summary>
    public TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.AiAgent value
    )
    {
        Type = "ai_agent";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of TicketSecondaryAssigneeChangedEventResponseAuthor with <see cref="TicketSecondaryAssigneeChangedEventResponseAuthor.HumanAgent"/>.
    /// </summary>
    public TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.HumanAgent value
    )
    {
        Type = "human_agent";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of TicketSecondaryAssigneeChangedEventResponseAuthor with <see cref="TicketSecondaryAssigneeChangedEventResponseAuthor.Requester"/>.
    /// </summary>
    public TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.Requester value
    )
    {
        Type = "requester";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of TicketSecondaryAssigneeChangedEventResponseAuthor with <see cref="TicketSecondaryAssigneeChangedEventResponseAuthor.ThirdParty"/>.
    /// </summary>
    public TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.ThirdParty value
    )
    {
        Type = "third_party";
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
    /// Returns true if <see cref="Type"/> is "ai_agent"
    /// </summary>
    public bool IsAiAgent => Type == "ai_agent";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "human_agent"
    /// </summary>
    public bool IsHumanAgent => Type == "human_agent";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "requester"
    /// </summary>
    public bool IsRequester => Type == "requester";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "third_party"
    /// </summary>
    public bool IsThirdParty => Type == "third_party";

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.TicketEventAiAgentAuthorResponse"/> if <see cref="Type"/> is 'ai_agent', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'ai_agent'.</exception>
    public global::ElevenLabs.TicketEventAiAgentAuthorResponse AsAiAgent() =>
        IsAiAgent
            ? (global::ElevenLabs.TicketEventAiAgentAuthorResponse)Value!
            : throw new global::System.Exception(
                "TicketSecondaryAssigneeChangedEventResponseAuthor.Type is not 'ai_agent'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.TicketEventHumanAgentAuthorResponse"/> if <see cref="Type"/> is 'human_agent', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'human_agent'.</exception>
    public global::ElevenLabs.TicketEventHumanAgentAuthorResponse AsHumanAgent() =>
        IsHumanAgent
            ? (global::ElevenLabs.TicketEventHumanAgentAuthorResponse)Value!
            : throw new global::System.Exception(
                "TicketSecondaryAssigneeChangedEventResponseAuthor.Type is not 'human_agent'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.TicketEventRequesterAuthorResponse"/> if <see cref="Type"/> is 'requester', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'requester'.</exception>
    public global::ElevenLabs.TicketEventRequesterAuthorResponse AsRequester() =>
        IsRequester
            ? (global::ElevenLabs.TicketEventRequesterAuthorResponse)Value!
            : throw new global::System.Exception(
                "TicketSecondaryAssigneeChangedEventResponseAuthor.Type is not 'requester'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.TicketEventThirdPartyAuthorResponse"/> if <see cref="Type"/> is 'third_party', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'third_party'.</exception>
    public global::ElevenLabs.TicketEventThirdPartyAuthorResponse AsThirdParty() =>
        IsThirdParty
            ? (global::ElevenLabs.TicketEventThirdPartyAuthorResponse)Value!
            : throw new global::System.Exception(
                "TicketSecondaryAssigneeChangedEventResponseAuthor.Type is not 'third_party'"
            );

    public T Match<T>(
        Func<global::ElevenLabs.TicketEventAiAgentAuthorResponse, T> onAiAgent,
        Func<global::ElevenLabs.TicketEventHumanAgentAuthorResponse, T> onHumanAgent,
        Func<global::ElevenLabs.TicketEventRequesterAuthorResponse, T> onRequester,
        Func<global::ElevenLabs.TicketEventThirdPartyAuthorResponse, T> onThirdParty,
        Func<string, object?, T> onUnknown_
    )
    {
        return Type switch
        {
            "ai_agent" => onAiAgent(AsAiAgent()),
            "human_agent" => onHumanAgent(AsHumanAgent()),
            "requester" => onRequester(AsRequester()),
            "third_party" => onThirdParty(AsThirdParty()),
            _ => onUnknown_(Type, Value),
        };
    }

    public void Visit(
        Action<global::ElevenLabs.TicketEventAiAgentAuthorResponse> onAiAgent,
        Action<global::ElevenLabs.TicketEventHumanAgentAuthorResponse> onHumanAgent,
        Action<global::ElevenLabs.TicketEventRequesterAuthorResponse> onRequester,
        Action<global::ElevenLabs.TicketEventThirdPartyAuthorResponse> onThirdParty,
        Action<string, object?> onUnknown_
    )
    {
        switch (Type)
        {
            case "ai_agent":
                onAiAgent(AsAiAgent());
                break;
            case "human_agent":
                onHumanAgent(AsHumanAgent());
                break;
            case "requester":
                onRequester(AsRequester());
                break;
            case "third_party":
                onThirdParty(AsThirdParty());
                break;
            default:
                onUnknown_(Type, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.TicketEventAiAgentAuthorResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsAiAgent(out global::ElevenLabs.TicketEventAiAgentAuthorResponse? value)
    {
        if (Type == "ai_agent")
        {
            value = (global::ElevenLabs.TicketEventAiAgentAuthorResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.TicketEventHumanAgentAuthorResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsHumanAgent(out global::ElevenLabs.TicketEventHumanAgentAuthorResponse? value)
    {
        if (Type == "human_agent")
        {
            value = (global::ElevenLabs.TicketEventHumanAgentAuthorResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.TicketEventRequesterAuthorResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsRequester(out global::ElevenLabs.TicketEventRequesterAuthorResponse? value)
    {
        if (Type == "requester")
        {
            value = (global::ElevenLabs.TicketEventRequesterAuthorResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.TicketEventThirdPartyAuthorResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsThirdParty(out global::ElevenLabs.TicketEventThirdPartyAuthorResponse? value)
    {
        if (Type == "third_party")
        {
            value = (global::ElevenLabs.TicketEventThirdPartyAuthorResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.AiAgent value
    ) => new(value);

    public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.HumanAgent value
    ) => new(value);

    public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.Requester value
    ) => new(value);

    public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor(
        TicketSecondaryAssigneeChangedEventResponseAuthor.ThirdParty value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<TicketSecondaryAssigneeChangedEventResponseAuthor>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(TicketSecondaryAssigneeChangedEventResponseAuthor).IsAssignableFrom(
                typeToConvert
            );

        public override TicketSecondaryAssigneeChangedEventResponseAuthor Read(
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
                "ai_agent" =>
                    json.Deserialize<global::ElevenLabs.TicketEventAiAgentAuthorResponse?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.TicketEventAiAgentAuthorResponse"
                        ),
                "human_agent" =>
                    json.Deserialize<global::ElevenLabs.TicketEventHumanAgentAuthorResponse?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.TicketEventHumanAgentAuthorResponse"
                        ),
                "requester" =>
                    json.Deserialize<global::ElevenLabs.TicketEventRequesterAuthorResponse?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.TicketEventRequesterAuthorResponse"
                        ),
                "third_party" =>
                    json.Deserialize<global::ElevenLabs.TicketEventThirdPartyAuthorResponse?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.TicketEventThirdPartyAuthorResponse"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            return new TicketSecondaryAssigneeChangedEventResponseAuthor(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TicketSecondaryAssigneeChangedEventResponseAuthor value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Type switch
                {
                    "ai_agent" => JsonSerializer.SerializeToNode(value.Value, options),
                    "human_agent" => JsonSerializer.SerializeToNode(value.Value, options),
                    "requester" => JsonSerializer.SerializeToNode(value.Value, options),
                    "third_party" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["type"] = value.Type;
            json.WriteTo(writer, options);
        }

        public override TicketSecondaryAssigneeChangedEventResponseAuthor ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new TicketSecondaryAssigneeChangedEventResponseAuthor(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            TicketSecondaryAssigneeChangedEventResponseAuthor value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Type);
        }
    }

    /// <summary>
    /// Discriminated union type for ai_agent
    /// </summary>
    [Serializable]
    public struct AiAgent
    {
        public AiAgent(global::ElevenLabs.TicketEventAiAgentAuthorResponse value)
        {
            Value = value;
        }

        internal global::ElevenLabs.TicketEventAiAgentAuthorResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor.AiAgent(
            global::ElevenLabs.TicketEventAiAgentAuthorResponse value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for human_agent
    /// </summary>
    [Serializable]
    public struct HumanAgent
    {
        public HumanAgent(global::ElevenLabs.TicketEventHumanAgentAuthorResponse value)
        {
            Value = value;
        }

        internal global::ElevenLabs.TicketEventHumanAgentAuthorResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor.HumanAgent(
            global::ElevenLabs.TicketEventHumanAgentAuthorResponse value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for requester
    /// </summary>
    [Serializable]
    public struct Requester
    {
        public Requester(global::ElevenLabs.TicketEventRequesterAuthorResponse value)
        {
            Value = value;
        }

        internal global::ElevenLabs.TicketEventRequesterAuthorResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor.Requester(
            global::ElevenLabs.TicketEventRequesterAuthorResponse value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for third_party
    /// </summary>
    [Serializable]
    public struct ThirdParty
    {
        public ThirdParty(global::ElevenLabs.TicketEventThirdPartyAuthorResponse value)
        {
            Value = value;
        }

        internal global::ElevenLabs.TicketEventThirdPartyAuthorResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator TicketSecondaryAssigneeChangedEventResponseAuthor.ThirdParty(
            global::ElevenLabs.TicketEventThirdPartyAuthorResponse value
        ) => new(value);
    }
}
