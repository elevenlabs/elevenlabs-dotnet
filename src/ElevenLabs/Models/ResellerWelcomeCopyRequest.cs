using ElevenLabs;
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

namespace ElevenLabs.Reception;

/// <summary>A partner's welcome copy; subject, heading and button label cannot be blank.</summary>
[Serializable]
public record ResellerWelcomeCopyRequest : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("details_table")]
    public IEnumerable<BookingDetailRow>? DetailsTable { get; set; }

    [JsonPropertyName("subject")]
    public IEnumerable<ResellerWelcomeCopyRequestSubjectItem>? Subject { get; set; }

    [JsonPropertyName("heading")]
    public IEnumerable<ResellerWelcomeCopyRequestHeadingItem>? Heading { get; set; }

    [JsonPropertyName("greeting")]
    public IEnumerable<ResellerWelcomeCopyRequestGreetingItem>? Greeting { get; set; }

    [JsonPropertyName("intro")]
    public IEnumerable<ResellerWelcomeCopyRequestIntroItem>? Intro { get; set; }

    [JsonPropertyName("body")]
    public IEnumerable<ResellerWelcomeCopyRequestBodyItem>? Body { get; set; }

    [JsonPropertyName("cta_label")]
    public IEnumerable<ResellerWelcomeCopyRequestCtaLabelItem>? CtaLabel { get; set; }

    [JsonPropertyName("closing")]
    public IEnumerable<ResellerWelcomeCopyRequestClosingItem>? Closing { get; set; }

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
    public virtual bool Equals(ResellerWelcomeCopyRequest? other)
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
            && ValueEquality.AreEqual(DetailsTable, other.DetailsTable)
            && ValueEquality.AreEqual(Subject, other.Subject)
            && ValueEquality.AreEqual(Heading, other.Heading)
            && ValueEquality.AreEqual(Greeting, other.Greeting)
            && ValueEquality.AreEqual(Intro, other.Intro)
            && ValueEquality.AreEqual(Body, other.Body)
            && ValueEquality.AreEqual(CtaLabel, other.CtaLabel)
            && ValueEquality.AreEqual(Closing, other.Closing)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(DetailsTable);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Subject);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Heading);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Greeting);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Intro);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Body);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CtaLabel);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Closing);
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
