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
public record GetPhoneNumberInboundSipTrunkConfigResponseModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>List of IP addresses that are allowed to use the trunk. Each item in the list can be an individual IP address or a Classless Inter-Domain Routing notation representing a CIDR block.</value>
    [JsonPropertyName("allowed_addresses")]
    public IEnumerable<string> AllowedAddresses { get; set; } = new List<string>();

    /// <value>List of phone numbers that are allowed to use the trunk.</value>
    [JsonPropertyName("allowed_numbers")]
    public IEnumerable<string>? AllowedNumbers { get; set; }

    [JsonPropertyName("media_encryption")]
    public required SipMediaEncryptionEnum MediaEncryption { get; set; }

    /// <value>Whether authentication credentials are configured</value>
    [JsonPropertyName("has_auth_credentials")]
    public required bool HasAuthCredentials { get; set; }

    /// <value>SIP trunk username (if available)</value>
    [JsonPropertyName("username")]
    public string? Username { get; set; }

    /// <value>Domains of remote SIP servers used to validate TLS certificates.</value>
    [JsonPropertyName("remote_domains")]
    public IEnumerable<string>? RemoteDomains { get; set; }

    /// <value>Map of dynamic variable name to header name for attributes_to_headers</value>
    [JsonPropertyName("attributes_to_headers")]
    public Dictionary<string, string>? AttributesToHeaders { get; set; }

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
    public virtual bool Equals(GetPhoneNumberInboundSipTrunkConfigResponseModel? other)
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
            && ValueEquality.AreEqual(AllowedAddresses, other.AllowedAddresses)
            && ValueEquality.AreEqual(AllowedNumbers, other.AllowedNumbers)
            && ValueEquality.AreEqual(MediaEncryption, other.MediaEncryption)
            && ValueEquality.AreEqual(HasAuthCredentials, other.HasAuthCredentials)
            && ValueEquality.AreEqual(Username, other.Username)
            && ValueEquality.AreEqual(RemoteDomains, other.RemoteDomains)
            && ValueEquality.AreEqual(AttributesToHeaders, other.AttributesToHeaders)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AllowedAddresses);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AllowedNumbers);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MediaEncryption);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(HasAuthCredentials);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Username);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(RemoteDomains);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AttributesToHeaders);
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
