// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using ElevenLabs.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[JsonConverter(typeof(McpToolCallClientEventMcpToolCall.JsonConverter))]
[Serializable]
public record McpToolCallClientEventMcpToolCall
{
    internal McpToolCallClientEventMcpToolCall(string type, object? value)
    {
        State = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of McpToolCallClientEventMcpToolCall with <see cref="McpToolCallClientEventMcpToolCall.Loading"/>.
    /// </summary>
    public McpToolCallClientEventMcpToolCall(McpToolCallClientEventMcpToolCall.Loading value)
    {
        State = "loading";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of McpToolCallClientEventMcpToolCall with <see cref="McpToolCallClientEventMcpToolCall.AwaitingApproval"/>.
    /// </summary>
    public McpToolCallClientEventMcpToolCall(
        McpToolCallClientEventMcpToolCall.AwaitingApproval value
    )
    {
        State = "awaiting_approval";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of McpToolCallClientEventMcpToolCall with <see cref="McpToolCallClientEventMcpToolCall.Success"/>.
    /// </summary>
    public McpToolCallClientEventMcpToolCall(McpToolCallClientEventMcpToolCall.Success value)
    {
        State = "success";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of McpToolCallClientEventMcpToolCall with <see cref="McpToolCallClientEventMcpToolCall.Failure"/>.
    /// </summary>
    public McpToolCallClientEventMcpToolCall(McpToolCallClientEventMcpToolCall.Failure value)
    {
        State = "failure";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="State"/> is "loading"
    /// </summary>
    public bool IsLoading => State == "loading";

    /// <summary>
    /// Returns true if <see cref="State"/> is "awaiting_approval"
    /// </summary>
    public bool IsAwaitingApproval => State == "awaiting_approval";

    /// <summary>
    /// Returns true if <see cref="State"/> is "success"
    /// </summary>
    public bool IsSuccess => State == "success";

    /// <summary>
    /// Returns true if <see cref="State"/> is "failure"
    /// </summary>
    public bool IsFailure => State == "failure";

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.McpToolCallClientEventLoadingData"/> if <see cref="State"/> is 'loading', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="State"/> is not 'loading'.</exception>
    public global::ElevenLabs.McpToolCallClientEventLoadingData AsLoading() =>
        IsLoading
            ? (global::ElevenLabs.McpToolCallClientEventLoadingData)Value!
            : throw new global::System.Exception(
                "McpToolCallClientEventMcpToolCall.State is not 'loading'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData"/> if <see cref="State"/> is 'awaiting_approval', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="State"/> is not 'awaiting_approval'.</exception>
    public global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData AsAwaitingApproval() =>
        IsAwaitingApproval
            ? (global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData)Value!
            : throw new global::System.Exception(
                "McpToolCallClientEventMcpToolCall.State is not 'awaiting_approval'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.McpToolCallClientEventSuccessData"/> if <see cref="State"/> is 'success', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="State"/> is not 'success'.</exception>
    public global::ElevenLabs.McpToolCallClientEventSuccessData AsSuccess() =>
        IsSuccess
            ? (global::ElevenLabs.McpToolCallClientEventSuccessData)Value!
            : throw new global::System.Exception(
                "McpToolCallClientEventMcpToolCall.State is not 'success'"
            );

    /// <summary>
    /// Returns the value as a <see cref="global::ElevenLabs.McpToolCallClientEventFailureData"/> if <see cref="State"/> is 'failure', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="State"/> is not 'failure'.</exception>
    public global::ElevenLabs.McpToolCallClientEventFailureData AsFailure() =>
        IsFailure
            ? (global::ElevenLabs.McpToolCallClientEventFailureData)Value!
            : throw new global::System.Exception(
                "McpToolCallClientEventMcpToolCall.State is not 'failure'"
            );

    public T Match<T>(
        Func<global::ElevenLabs.McpToolCallClientEventLoadingData, T> onLoading,
        Func<global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData, T> onAwaitingApproval,
        Func<global::ElevenLabs.McpToolCallClientEventSuccessData, T> onSuccess,
        Func<global::ElevenLabs.McpToolCallClientEventFailureData, T> onFailure,
        Func<string, object?, T> onUnknown_
    )
    {
        return State switch
        {
            "loading" => onLoading(AsLoading()),
            "awaiting_approval" => onAwaitingApproval(AsAwaitingApproval()),
            "success" => onSuccess(AsSuccess()),
            "failure" => onFailure(AsFailure()),
            _ => onUnknown_(State, Value),
        };
    }

    public void Visit(
        Action<global::ElevenLabs.McpToolCallClientEventLoadingData> onLoading,
        Action<global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData> onAwaitingApproval,
        Action<global::ElevenLabs.McpToolCallClientEventSuccessData> onSuccess,
        Action<global::ElevenLabs.McpToolCallClientEventFailureData> onFailure,
        Action<string, object?> onUnknown_
    )
    {
        switch (State)
        {
            case "loading":
                onLoading(AsLoading());
                break;
            case "awaiting_approval":
                onAwaitingApproval(AsAwaitingApproval());
                break;
            case "success":
                onSuccess(AsSuccess());
                break;
            case "failure":
                onFailure(AsFailure());
                break;
            default:
                onUnknown_(State, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.McpToolCallClientEventLoadingData"/> and returns true if successful.
    /// </summary>
    public bool TryAsLoading(out global::ElevenLabs.McpToolCallClientEventLoadingData? value)
    {
        if (State == "loading")
        {
            value = (global::ElevenLabs.McpToolCallClientEventLoadingData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData"/> and returns true if successful.
    /// </summary>
    public bool TryAsAwaitingApproval(
        out global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData? value
    )
    {
        if (State == "awaiting_approval")
        {
            value = (global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.McpToolCallClientEventSuccessData"/> and returns true if successful.
    /// </summary>
    public bool TryAsSuccess(out global::ElevenLabs.McpToolCallClientEventSuccessData? value)
    {
        if (State == "success")
        {
            value = (global::ElevenLabs.McpToolCallClientEventSuccessData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="global::ElevenLabs.McpToolCallClientEventFailureData"/> and returns true if successful.
    /// </summary>
    public bool TryAsFailure(out global::ElevenLabs.McpToolCallClientEventFailureData? value)
    {
        if (State == "failure")
        {
            value = (global::ElevenLabs.McpToolCallClientEventFailureData)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator McpToolCallClientEventMcpToolCall(
        McpToolCallClientEventMcpToolCall.Loading value
    ) => new(value);

    public static implicit operator McpToolCallClientEventMcpToolCall(
        McpToolCallClientEventMcpToolCall.AwaitingApproval value
    ) => new(value);

    public static implicit operator McpToolCallClientEventMcpToolCall(
        McpToolCallClientEventMcpToolCall.Success value
    ) => new(value);

    public static implicit operator McpToolCallClientEventMcpToolCall(
        McpToolCallClientEventMcpToolCall.Failure value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<McpToolCallClientEventMcpToolCall>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(McpToolCallClientEventMcpToolCall).IsAssignableFrom(typeToConvert);

        public override McpToolCallClientEventMcpToolCall Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("state", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'state'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'state' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'state' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'state' is null");

            var value = discriminator switch
            {
                "loading" =>
                    json.Deserialize<global::ElevenLabs.McpToolCallClientEventLoadingData?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.McpToolCallClientEventLoadingData"
                        ),
                "awaiting_approval" =>
                    json.Deserialize<global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData"
                        ),
                "success" =>
                    json.Deserialize<global::ElevenLabs.McpToolCallClientEventSuccessData?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.McpToolCallClientEventSuccessData"
                        ),
                "failure" =>
                    json.Deserialize<global::ElevenLabs.McpToolCallClientEventFailureData?>(options)
                        ?? throw new JsonException(
                            "Failed to deserialize global::ElevenLabs.McpToolCallClientEventFailureData"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            return new McpToolCallClientEventMcpToolCall(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            McpToolCallClientEventMcpToolCall value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.State switch
                {
                    "loading" => JsonSerializer.SerializeToNode(value.Value, options),
                    "awaiting_approval" => JsonSerializer.SerializeToNode(value.Value, options),
                    "success" => JsonSerializer.SerializeToNode(value.Value, options),
                    "failure" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["state"] = value.State;
            json.WriteTo(writer, options);
        }

        public override McpToolCallClientEventMcpToolCall ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new McpToolCallClientEventMcpToolCall(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            McpToolCallClientEventMcpToolCall value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.State);
        }
    }

    /// <summary>
    /// Discriminated union type for loading
    /// </summary>
    [Serializable]
    public struct Loading
    {
        public Loading(global::ElevenLabs.McpToolCallClientEventLoadingData value)
        {
            Value = value;
        }

        internal global::ElevenLabs.McpToolCallClientEventLoadingData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator McpToolCallClientEventMcpToolCall.Loading(
            global::ElevenLabs.McpToolCallClientEventLoadingData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for awaiting_approval
    /// </summary>
    [Serializable]
    public struct AwaitingApproval
    {
        public AwaitingApproval(global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData value)
        {
            Value = value;
        }

        internal global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator McpToolCallClientEventMcpToolCall.AwaitingApproval(
            global::ElevenLabs.McpToolCallClientEventAwaitingApprovalData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for success
    /// </summary>
    [Serializable]
    public struct Success
    {
        public Success(global::ElevenLabs.McpToolCallClientEventSuccessData value)
        {
            Value = value;
        }

        internal global::ElevenLabs.McpToolCallClientEventSuccessData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator McpToolCallClientEventMcpToolCall.Success(
            global::ElevenLabs.McpToolCallClientEventSuccessData value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for failure
    /// </summary>
    [Serializable]
    public struct Failure
    {
        public Failure(global::ElevenLabs.McpToolCallClientEventFailureData value)
        {
            Value = value;
        }

        internal global::ElevenLabs.McpToolCallClientEventFailureData Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator McpToolCallClientEventMcpToolCall.Failure(
            global::ElevenLabs.McpToolCallClientEventFailureData value
        ) => new(value);
    }
}
