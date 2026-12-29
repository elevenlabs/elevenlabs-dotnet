using System.Text;
using System.Text.Json;

namespace ElevenLabs.Wif;

/// <summary>
/// Workload identity federation settings: which pool and API key to exchange for, and where the workload's own
/// ID token comes from. Set them as <see cref="ClientOptions.WorkloadIdentity"/>; the client then sends a
/// short-lived access token instead of an API key.
/// <code>
/// var client = new ElevenLabsClient(clientOptions: new ClientOptions
/// {
///     WorkloadIdentity = new WorkloadIdentityCredentials(
///         pool: "urn:elevenlabs-xi:workload_identity_federation:pool_123",
///         resource: "urn:elevenlabs-xi:api_key:key_123",
///         tokenSource: TokenSource.GitHubActions()),
/// });
/// </code>
/// Invalid settings throw a <see cref="WorkloadIdentityException"/> with category <c>config_invalid</c>.
/// </summary>
public sealed class WorkloadIdentityCredentials
{
    internal const string ConfigEnv = "ELEVENLABS_WIF_CONFIG";
    private const string ConfigType = "elevenlabs_workload_identity_federation";
    private const string PoolPrefix = "urn:elevenlabs-xi:workload_identity_federation:";
    private const string ResourcePrefix = "urn:elevenlabs-xi:api_key:";

    private static readonly HashSet<string> TopLevelFields =
    [
        "type",
        "version",
        "pool",
        "resource",
        "scope",
        "token_source",
    ];

    private static readonly SortedDictionary<string, HashSet<string>> SourceFields = new(
        StringComparer.Ordinal
    )
    {
        ["file"] = ["type", "path", "format", "json_field"],
        ["env"] = ["type", "name"],
        ["github_actions"] = ["type", "audience"],
        ["gcp"] = ["type", "audience"],
        ["azure"] = ["type", "audience", "client_id"],
        ["aws"] = ["type", "audience"],
    };

    /// <param name="pool">The workload identity pool URN, <c>urn:elevenlabs-xi:workload_identity_federation:&lt;id&gt;</c>.</param>
    /// <param name="resource">The API key URN, <c>urn:elevenlabs-xi:api_key:&lt;id&gt;</c>.</param>
    /// <param name="tokenSource">Where the workload's ID token comes from.</param>
    /// <param name="scope">Optionally narrows the access token: space-separated permissions.</param>
    public WorkloadIdentityCredentials(
        string pool,
        string resource,
        TokenSource tokenSource,
        string? scope = null
    )
        : this(pool, resource, scope, tokenSource, "argument") { }

    private WorkloadIdentityCredentials(
        string? pool,
        string? resource,
        string? scope,
        TokenSource? source,
        string origin
    )
    {
        if (pool == null || !pool.StartsWith(PoolPrefix, StringComparison.Ordinal) || pool == PoolPrefix)
        {
            throw WorkloadIdentityException.ConfigInvalid("pool must start with " + PoolPrefix);
        }
        if (
            resource == null
            || !resource.StartsWith(ResourcePrefix, StringComparison.Ordinal)
            || resource == ResourcePrefix
        )
        {
            throw WorkloadIdentityException.ConfigInvalid("resource must start with " + ResourcePrefix);
        }
        if (source == null)
        {
            throw WorkloadIdentityException.ConfigInvalid("token_source is required");
        }
        Pool = pool;
        Resource = resource;
        Scope = string.IsNullOrEmpty(scope) ? null : scope;
        // A built-in source without an audience gets a copy with the pool; the caller's object is left alone.
        TokenSource = source.WithDefaultAudience(pool);
        Origin = origin;
    }

    /// <summary>The workload identity pool URN.</summary>
    public string Pool { get; }

    /// <summary>The API key URN.</summary>
    public string Resource { get; }

    /// <summary>The requested scope, space-separated; null for the API key's full permissions.</summary>
    public string? Scope { get; }

    public TokenSource TokenSource { get; }

    /// <summary>Where the credentials came from, for the debug log.</summary>
    internal string Origin { get; }

    public override string ToString() =>
        "WorkloadIdentityCredentials{pool=" + Pool + " resource=" + Resource + "}";

    /// <summary>Reads a WIF config file; a relative file source path is relative to the config's directory.</summary>
    public static WorkloadIdentityCredentials FromFile(string path)
    {
        byte[] data;
        try
        {
            data = global::System.IO.File.ReadAllBytes(path);
        }
        catch (Exception e)
        {
            throw WorkloadIdentityException.ConfigInvalid("cannot read " + path + ": " + Files.Reason(e));
        }
        var directory = global::System.IO.Path.GetDirectoryName(global::System.IO.Path.GetFullPath(path));
        return FromConfig(data, directory, "WIF config " + path, path + " is not valid JSON");
    }

    /// <summary>
    /// Parses a WIF config document; <paramref name="baseDirectory"/> anchors a relative file source path.
    /// Platforms loading tenant configs should check pool and resource first.
    /// </summary>
    public static WorkloadIdentityCredentials FromConfig(string config, string? baseDirectory = null) =>
        FromConfig(
            Encoding.UTF8.GetBytes(config),
            baseDirectory,
            "WIF config object",
            "the config is not valid JSON"
        );

    /// <summary>Reads the file ELEVENLABS_WIF_CONFIG names; null when the variable is unset.</summary>
    public static WorkloadIdentityCredentials? FromEnvironment()
    {
        var path = Env.Get(ConfigEnv);
        return path == null ? null : FromFile(path);
    }

    private static WorkloadIdentityCredentials FromConfig(
        byte[] data,
        string? baseDirectory,
        string origin,
        string notJson
    )
    {
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(data);
        }
        catch (JsonException)
        {
            throw WorkloadIdentityException.ConfigInvalid(notJson);
        }
        using (document)
        {
            var config = document.RootElement;
            if (config.ValueKind != JsonValueKind.Object)
            {
                throw WorkloadIdentityException.ConfigInvalid("the config must be a JSON object");
            }
            RejectUnknown(config, TopLevelFields, "config");
            if (
                !config.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
                || type.GetString() != ConfigType
            )
            {
                throw WorkloadIdentityException.ConfigInvalid("type must be " + ConfigType);
            }
            if (
                !config.TryGetProperty("version", out var version)
                || version.ValueKind != JsonValueKind.Number
                || version.GetDouble() != 1
            )
            {
                throw WorkloadIdentityException.ConfigInvalid("version must be 1");
            }
            var pool = StringField(config, "pool", "", true)!;
            var resource = StringField(config, "resource", "", true)!;
            var scope = StringField(config, "scope", "", false);
            if (
                !config.TryGetProperty("token_source", out var source)
                || source.ValueKind != JsonValueKind.Object
            )
            {
                throw WorkloadIdentityException.ConfigInvalid("token_source is required");
            }
            return new WorkloadIdentityCredentials(
                pool,
                resource,
                scope,
                SourceFromConfig(source, pool, baseDirectory),
                origin
            );
        }
    }

    private static TokenSource SourceFromConfig(JsonElement source, string pool, string? baseDirectory)
    {
        var kind =
            source.TryGetProperty("type", out var typeNode) && typeNode.ValueKind == JsonValueKind.String
                ? typeNode.GetString()!
                : "";
        if (!SourceFields.TryGetValue(kind, out var allowed))
        {
            throw WorkloadIdentityException.ConfigInvalid(
                "token_source.type must be one of " + string.Join(", ", SourceFields.Keys)
            );
        }
        RejectUnknown(source, allowed, "token_source");
        const string prefix = "token_source.";
        var audience = StringField(source, "audience", prefix, false) ?? pool;
        switch (kind)
        {
            case "file":
            {
                var path = StringField(source, "path", prefix, true)!;
                if (!global::System.IO.Path.IsPathRooted(path) && baseDirectory != null)
                {
                    path = global::System.IO.Path.Combine(baseDirectory, path);
                }
                var format = StringField(source, "format", prefix, false) ?? "text";
                if (format != "text" && format != "json")
                {
                    throw WorkloadIdentityException.ConfigInvalid(
                        "token_source.format must be text or json"
                    );
                }
                var jsonField = StringField(source, "json_field", prefix, format == "json");
                return new FileSource(path, format, jsonField);
            }
            case "env":
                return new EnvSource(StringField(source, "name", prefix, true)!);
            case "github_actions":
                return new GitHubActionsSource(audience);
            case "gcp":
                return new GcpSource(audience);
            case "azure":
                return new AzureSource(audience, StringField(source, "client_id", prefix, false));
            default:
                return new AwsSource(audience);
        }
    }

    private static void RejectUnknown(JsonElement value, HashSet<string> allowed, string where)
    {
        var unknown = value
            .EnumerateObject()
            .Select(p => p.Name)
            .Where(name => !allowed.Contains(name))
            .OrderBy(name => name, StringComparer.Ordinal)
            .FirstOrDefault();
        if (unknown != null)
        {
            throw WorkloadIdentityException.ConfigInvalid("unknown field " + where + "." + unknown);
        }
    }

    /// <summary>The field's string value; null when absent or JSON null and not required.</summary>
    private static string? StringField(JsonElement value, string key, string prefix, bool required)
    {
        if (!value.TryGetProperty(key, out var field) || field.ValueKind == JsonValueKind.Null)
        {
            if (required)
            {
                throw WorkloadIdentityException.ConfigInvalid(prefix + key + " is required");
            }
            return null;
        }
        if (field.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(field.GetString()))
        {
            throw WorkloadIdentityException.ConfigInvalid(prefix + key + " must be a non-empty string");
        }
        return field.GetString();
    }
}
