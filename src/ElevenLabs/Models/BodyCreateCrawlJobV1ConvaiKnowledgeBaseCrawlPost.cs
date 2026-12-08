using ElevenLabs;
using ElevenLabs.Agents;
using ElevenLabs.Agents.Conversations;
using ElevenLabs.Agents.Dashboard;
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

namespace ElevenLabs.Agents.KnowledgeBase;

[Serializable]
public record BodyCreateCrawlJobV1ConvaiKnowledgeBaseCrawlPost : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>URL to a page of documentation that the agent will have access to in order to interact with users.</value>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <value>Deprecated - this field is a no-op and will be removed in a future version.</value>
    [JsonPropertyName("max_depth")]
    public int? MaxDepth { get; set; }

    /// <value>Maximum number of pages to crawl (1-10,000), defaults to 1000.</value>
    [JsonPropertyName("max_pages")]
    public int? MaxPages { get; set; }

    /// <value>If set, only URLs that match this pattern are included.</value>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }

    /// <value>If set, URLs that match any of these patterns are skipped, even if they match `pattern`.</value>
    [JsonPropertyName("exclude_patterns")]
    public IEnumerable<string>? ExcludePatterns { get; set; }

    /// <value>List of URLs to crawl from sitemap (optional, overrides automatic URL discovery).</value>
    [JsonPropertyName("sitemap_urls")]
    public IEnumerable<string>? SitemapUrls { get; set; }

    /// <value>If set, the created document or folder will be placed inside the given folder.</value>
    [JsonPropertyName("parent_folder_id")]
    public string? ParentFolderId { get; set; }

    /// <value>Whether to enable auto-sync for this URL document.</value>
    [JsonPropertyName("enable_auto_sync")]
    public bool? EnableAutoSync { get; set; }

    /// <value>Whether to automatically remove the document if the URL becomes unavailable. Only applicable when auto-sync is enabled.</value>
    [JsonPropertyName("auto_remove")]
    public bool? AutoRemove { get; set; }

    /// <value>Automatically discover and add new pages during auto-sync: pages linked from already-crawled pages for website crawls, or new sitemap entries matching `pattern` and `exclude_patterns` for sitemap crawls. Requires enable_auto_sync=true.</value>
    [JsonPropertyName("auto_discover")]
    public bool? AutoDiscover { get; set; }

    /// <value>Minimum frequency (in days) at which the underlying eligible documents are refreshed. The actual interval may be shorter, never longer. Defaults to 7, tightened to the parent folder's frequency if that is stricter. Only applicable when auto-sync is enabled.</value>
    [JsonPropertyName("minimum_frequency_days")]
    public int? MinimumFrequencyDays { get; set; }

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
    public virtual bool Equals(BodyCreateCrawlJobV1ConvaiKnowledgeBaseCrawlPost? other)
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
            && ValueEquality.AreEqual(Url, other.Url)
            && ValueEquality.AreEqual(MaxDepth, other.MaxDepth)
            && ValueEquality.AreEqual(MaxPages, other.MaxPages)
            && ValueEquality.AreEqual(Pattern, other.Pattern)
            && ValueEquality.AreEqual(ExcludePatterns, other.ExcludePatterns)
            && ValueEquality.AreEqual(SitemapUrls, other.SitemapUrls)
            && ValueEquality.AreEqual(ParentFolderId, other.ParentFolderId)
            && ValueEquality.AreEqual(EnableAutoSync, other.EnableAutoSync)
            && ValueEquality.AreEqual(AutoRemove, other.AutoRemove)
            && ValueEquality.AreEqual(AutoDiscover, other.AutoDiscover)
            && ValueEquality.AreEqual(MinimumFrequencyDays, other.MinimumFrequencyDays)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Url);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MaxDepth);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MaxPages);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Pattern);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ExcludePatterns);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(SitemapUrls);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ParentFolderId);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(EnableAutoSync);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AutoRemove);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(AutoDiscover);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(MinimumFrequencyDays);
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
