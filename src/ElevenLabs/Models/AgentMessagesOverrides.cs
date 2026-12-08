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
public record AgentMessagesOverrides : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <value>The prompt for the agent</value>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }

    /// <value>The LLM to query with the prompt and the chat history. If using data residency, the LLM must be supported in the data residency environment</value>
    [JsonPropertyName("llm")]
    public Llm? Llm { get; set; }

    /// <value>Language of the agent</value>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <value>If set, only these tools are available in the conversation, including tools on workflow nodes. Each ID must be attached to the agent.</value>
    [JsonPropertyName("tool_ids")]
    public IEnumerable<string>? ToolIds { get; set; }

    /// <value>If set, the agent uses only these native MCP servers. Each ID must be attached to the agent.</value>
    [JsonPropertyName("native_mcp_server_ids")]
    public IEnumerable<string>? NativeMcpServerIds { get; set; }

    /// <value>If set, the agent uses only these knowledge base documents. Each ID must be attached to the agent.</value>
    [JsonPropertyName("knowledge_base_ids")]
    public IEnumerable<string>? KnowledgeBaseIds { get; set; }

    /// <value>If set, only these procedures are available to the starting agent. Each ID must be attached to that agent. An empty list disables all of that agent's procedures. Not applied after an agent transfer. Requires enable_procedure_ids_from_client.</value>
    [JsonPropertyName("procedure_ids")]
    public IEnumerable<string>? ProcedureIds { get; set; }

    /// <value>Extra fields for the request body that goes to the custom LLM.</value>
    [JsonPropertyName("custom_llm_extra_body")]
    public Dictionary<string, object?>? CustomLlmExtraBody { get; set; }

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
    public virtual bool Equals(AgentMessagesOverrides? other)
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
            && ValueEquality.AreEqual(Prompt, other.Prompt)
            && ValueEquality.AreEqual(Llm, other.Llm)
            && ValueEquality.AreEqual(Language, other.Language)
            && ValueEquality.AreEqual(ToolIds, other.ToolIds)
            && ValueEquality.AreEqual(NativeMcpServerIds, other.NativeMcpServerIds)
            && ValueEquality.AreEqual(KnowledgeBaseIds, other.KnowledgeBaseIds)
            && ValueEquality.AreEqual(ProcedureIds, other.ProcedureIds)
            && ValueEquality.AreEqual(CustomLlmExtraBody, other.CustomLlmExtraBody)
            && AdditionalProperties.Equals(other.AdditionalProperties);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Prompt);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Llm);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(Language);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ToolIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(NativeMcpServerIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(KnowledgeBaseIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(ProcedureIds);
            hash = (hash * 31) + ValueEquality.GetHashCodeOf(CustomLlmExtraBody);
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
