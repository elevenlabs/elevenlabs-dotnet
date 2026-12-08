using ElevenLabs.Agents;
using ElevenLabs.Agents.Conversations;
using ElevenLabs.Agents.Dashboard;
using ElevenLabs.Agents.KnowledgeBase;
using ElevenLabs.Agents.McpServers;
using ElevenLabs.Agents.OutboundCampaigns;
using ElevenLabs.Agents.Procedures;
using ElevenLabs.Agents.Tests;
using ElevenLabs.Agents.Widget;
using ElevenLabs.Core;
using ElevenLabs.CustomerSupport;
using ElevenLabs.CustomerSupport.Requesters;
using ElevenLabs.Dubbing;
using ElevenLabs.Dubbing.Project;
using ElevenLabs.Dubbing.Project.Language;
using ElevenLabs.EnvironmentVariables;
using ElevenLabs.Flows;
using ElevenLabs.Flows.Templates;
using ElevenLabs.History;
using ElevenLabs.Music;
using ElevenLabs.Productions;
using ElevenLabs.Productions.Orders;
using ElevenLabs.PronunciationDictionaries;
using ElevenLabs.Reception;
using ElevenLabs.Reception.Products;
using ElevenLabs.Reception.Receptionists;
using ElevenLabs.Reception.Team;
using ElevenLabs.Reception.Workspaces;
using ElevenLabs.ServiceAccounts;
using ElevenLabs.SpeechEngine;
using ElevenLabs.Studio;
using ElevenLabs.Studio.Projects;
using ElevenLabs.Studio.Projects.Chapters;
using ElevenLabs.Tokens;
using ElevenLabs.Voices;
using ElevenLabs.Voices.Pvc;
using ElevenLabs.Voices.Pvc.Verification;
using ElevenLabs.Workspace;
using ElevenLabs.Workspace.Analytics;
using ElevenLabs.Workspace.Groups;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace ElevenLabs;

[Serializable]
public record SipLogMessage : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("call_id")]
    public required string CallId { get; set; }

    [JsonPropertyName("phone_numbers")]
    public IEnumerable<string> PhoneNumbers { get; set; } = new List<string>();

    [JsonPropertyName("local_address")]
    public required string LocalAddress { get; set; }

    [JsonPropertyName("remote_address")]
    public required string RemoteAddress { get; set; }

    [JsonPropertyName("transport")]
    public required string Transport { get; set; }

    [JsonPropertyName("raw_message")]
    public required string RawMessage { get; set; }

    [JsonPropertyName("error_message")]
    public required string ErrorMessage { get; set; }

    [JsonPropertyName("direction")]
    public required SipLogMessageDirection Direction { get; set; }

    [JsonPropertyName("created_at_unix_micro")]
    public required int CreatedAtUnixMicro { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    /// <remarks>
    /// Written out rather than synthesized. A record's generated Equals compares every instance
    /// field, and `_extensionData` is a fresh Dictionary per instance compared by REFERENCE, so two
    /// identical models were never equal — silently defeating ==, Distinct(), HashSet membership,
    /// dictionary keys and test assertions for every model in the SDK. Excluding it loses nothing:
    /// it is a transient deserialization sink whose contents are copied into
    /// AdditionalProperties, which IS compared here.
    /// </remarks>
    public virtual bool Equals(SipLogMessage? other)
    {
        if (other is null)
        {
            return false;
        }
        if (ReferenceEquals(this, other))
        {
            return true;
        }
        // The synthesized record Equals compares EqualityContract, so a base instance never equals a
        // derived one. Hand-writing Equals drops that unless it is restated.
        if (EqualityContract != other.EqualityContract)
        {
            return false;
        }
        // Declared properties first: the additional-properties comparison walks a dictionary and
        // allocates a string per entry, and is the least likely of the three to differ, so letting
        // the cheap scalar comparisons short-circuit ahead of it matters for Distinct/HashSet over
        // large collections. Anchored on `true` so a model with no declared properties still emits
        // a valid expression.
        return true
            && ValueEquality.AreEqual(CallId, other.CallId)
            && ValueEquality.AreEqual(PhoneNumbers, other.PhoneNumbers)
            && ValueEquality.AreEqual(LocalAddress, other.LocalAddress)
            && ValueEquality.AreEqual(RemoteAddress, other.RemoteAddress)
            && ValueEquality.AreEqual(Transport, other.Transport)
            && ValueEquality.AreEqual(RawMessage, other.RawMessage)
            && ValueEquality.AreEqual(ErrorMessage, other.ErrorMessage)
            && ValueEquality.AreEqual(Direction, other.Direction)
            && ValueEquality.AreEqual(CreatedAtUnixMicro, other.CreatedAtUnixMicro)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CallId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(PhoneNumbers);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(LocalAddress);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RemoteAddress);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Transport);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RawMessage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ErrorMessage);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Direction);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CreatedAtUnixMicro);
            hash = (hash * 31) + AdditionalProperties.GetHashCode();
            return hash;
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
