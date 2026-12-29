using System.Text.RegularExpressions;

namespace ElevenLabs.Wif;

/// <summary>
/// Produces the workload's ID token, one per exchange; the SDK exchanges it for an ElevenLabs access token.
/// A built-in source created without an audience uses the credentials' pool.
/// </summary>
public abstract class TokenSource
{
    /// <summary>How long a <see cref="Callback"/> source may take before the attempt counts as failed.</summary>
    public static readonly TimeSpan CallbackTimeout = TimeSpan.FromSeconds(10);

    private protected TokenSource() { }

    /// <summary>Reads the token from a file on every exchange, such as a projected Kubernetes service account token.</summary>
    public static TokenSource File(string path) => new FileSource(path, "text", null);

    /// <summary>Reads the token from the string field <paramref name="jsonField"/> of a JSON file, on every exchange.</summary>
    public static TokenSource JsonFile(string path, string jsonField) =>
        new FileSource(path, "json", jsonField);

    /// <summary>Reads the token from an environment variable on every exchange.</summary>
    public static TokenSource EnvironmentVariable(string name) => new EnvSource(name);

    /// <summary>A GitHub Actions OIDC token; the job needs the <c>id-token: write</c> permission.</summary>
    public static TokenSource GitHubActions(string? audience = null) =>
        new GitHubActionsSource(audience);

    /// <summary>An ID token for the attached service account, from the GCE metadata server.</summary>
    public static TokenSource Gcp(string? audience = null) => new GcpSource(audience);

    /// <summary>A managed identity token from Azure VM IMDS (VMs and scale sets); <paramref name="clientId"/> selects a user-assigned identity.</summary>
    public static TokenSource Azure(string? audience = null, string? clientId = null) =>
        new AzureSource(audience, clientId);

    /// <summary>
    /// A web identity token from STS GetWebIdentityToken, signed with the workload's AWS credentials (env keys,
    /// ECS or EKS Pod Identity container credentials, or EC2 instance metadata).
    /// </summary>
    public static TokenSource Aws(string? audience = null) => new AwsSource(audience);

    /// <summary>
    /// Calls <paramref name="fetch"/> for each exchange, for platforms the built-in sources do not cover. Each
    /// call gets <see cref="CallbackTimeout"/>: the attempt counts as failed then, and the token passed in is
    /// cancelled.
    /// </summary>
    public static TokenSource Callback(Func<CancellationToken, Task<string>> fetch) =>
        new CallbackSource(fetch ?? throw new ArgumentNullException(nameof(fetch)));

    /// <summary>Names the source in errors.</summary>
    internal abstract string Describe();

    /// <summary>Whether its requests carry their own timeouts, so it runs without the callback cap.</summary>
    internal virtual bool IsBuiltIn => true;

    /// <summary>The source with the pool as audience when it has none; this one when it needs no audience.</summary>
    internal virtual TokenSource WithDefaultAudience(string pool) => this;

    /// <summary>One raw token; throws a <see cref="WorkloadIdentityException"/> on failure.</summary>
    internal abstract Task<string> FetchAsync(CancellationToken cancellationToken);
}

internal sealed class CallbackSource(Func<CancellationToken, Task<string>> fetch) : TokenSource
{
    internal override string Describe() => "callback source";

    internal override bool IsBuiltIn => false;

    internal override Task<string> FetchAsync(CancellationToken cancellationToken) =>
        fetch(cancellationToken);
}

/// <summary>Reads the source token from a file on every exchange.</summary>
internal sealed class FileSource : TokenSource
{
    internal readonly string Path;
    internal readonly string Format;
    internal readonly string? JsonField;

    internal FileSource(string path, string format, string? jsonField)
    {
        if (string.IsNullOrEmpty(path))
        {
            throw WorkloadIdentityException.ConfigInvalid("token_source.path is required");
        }
        if (format != "text" && format != "json")
        {
            throw WorkloadIdentityException.ConfigInvalid("token_source.format must be text or json");
        }
        if (format == "json" && string.IsNullOrEmpty(jsonField))
        {
            throw WorkloadIdentityException.ConfigInvalid("token_source.json_field is required");
        }
        Path = path;
        Format = format;
        JsonField = jsonField;
    }

    internal override string Describe() => "file source " + Path;

    internal override Task<string> FetchAsync(CancellationToken cancellationToken)
    {
        if (Directory.Exists(Path))
        {
            throw WorkloadIdentityException.SourceUnavailable(Describe() + " is not a regular file");
        }
        if (!global::System.IO.File.Exists(Path))
        {
            throw WorkloadIdentityException.SourceUnavailable(
                Describe() + ": no such file or directory"
            );
        }
        byte[] data;
        try
        {
            data = Files.ReadAtMost(Path, SourceHttp.MaxSourceTokenBytes + 1);
        }
        catch (Exception e)
        {
            throw WorkloadIdentityException.SourceUnavailable(Describe() + ": " + Files.Reason(e));
        }
        if (data.Length > SourceHttp.MaxSourceTokenBytes)
        {
            throw WorkloadIdentityException.SourceUnavailable(Describe() + " is over 16 KB");
        }
        if (Format == "json")
        {
            return Task.FromResult(
                SourceHttp.JsonString(data, JsonField!)
                    ?? throw WorkloadIdentityException.SourceUnavailable(
                        Describe() + " has no string field " + JsonField
                    )
            );
        }
        return Task.FromResult(SourceHttp.Utf8(data));
    }
}

/// <summary>Reads the source token from an environment variable on every exchange.</summary>
internal sealed class EnvSource : TokenSource
{
    internal readonly string Name;

    internal EnvSource(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw WorkloadIdentityException.ConfigInvalid("token_source.name is required");
        }
        Name = name;
    }

    internal override string Describe() => "env source " + Name;

    internal override Task<string> FetchAsync(CancellationToken cancellationToken) =>
        Task.FromResult(
            Env.Get(Name)
                ?? throw WorkloadIdentityException.SourceMisconfigured(Name + " is unset or empty")
        );
}

/// <summary>Requests a GitHub Actions OIDC token; the job needs the id-token: write permission.</summary>
internal sealed class GitHubActionsSource(string? audience) : TokenSource
{
    private const string UrlEnv = "ACTIONS_ID_TOKEN_REQUEST_URL";
    private const string TokenEnv = "ACTIONS_ID_TOKEN_REQUEST_TOKEN";

    internal readonly string? Audience = audience;

    internal override TokenSource WithDefaultAudience(string pool) =>
        string.IsNullOrEmpty(Audience) ? new GitHubActionsSource(pool) : this;

    internal override string Describe() => "github_actions source";

    internal override async Task<string> FetchAsync(CancellationToken cancellationToken)
    {
        var requestUrl = Env.Get(UrlEnv);
        var requestToken = Env.Get(TokenEnv);
        if (requestUrl == null || requestToken == null)
        {
            var missing =
                requestUrl == null && requestToken == null ? UrlEnv + " and " + TokenEnv
                : requestUrl == null ? UrlEnv
                : TokenEnv;
            throw WorkloadIdentityException.SourceMisconfigured(missing + " not set");
        }
        // The request token is a bearer credential: never sent over plain http off loopback.
        var url = Urls.ParseHttp(requestUrl);
        if (url == null || !Urls.IsHttpsOrLoopback(url))
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                UrlEnv + " must be https (plain http only on loopback)"
            );
        }
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            Query.Set(url, "audience", Audience ?? "")
        );
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + requestToken);
        var body = await SourceHttp
            .SendAsync(SourceHttp.Internet, request, Describe(), Describe())
            .ConfigureAwait(false);
        return SourceHttp.JsonString(body, "value")
            ?? throw WorkloadIdentityException.SourceUnavailable(Describe() + " response has no value");
    }
}

/// <summary>Requests an ID token for the attached service account from the GCE metadata server.</summary>
internal sealed class GcpSource(string? audience) : TokenSource
{
    private const string HostEnv = "GCE_METADATA_HOST";
    private const string DefaultHost = "metadata.google.internal";

    /// <summary>A host name or IP address, IPv6 in brackets, with an optional port.</summary>
    private static readonly Regex HostAndPort = new(
        @"^(?:[A-Za-z0-9.-]+|\[[0-9A-Fa-f:.]+\])(?::[0-9]{1,5})?$"
    );

    internal readonly string? Audience = audience;

    internal override TokenSource WithDefaultAudience(string pool) =>
        string.IsNullOrEmpty(Audience) ? new GcpSource(pool) : this;

    internal override string Describe() => "gcp source";

    internal override async Task<string> FetchAsync(CancellationToken cancellationToken)
    {
        var host = Env.GetOr(HostEnv, DefaultHost);
        // A value with a path, user info or other URL parts would move the request elsewhere.
        var url = HostAndPort.IsMatch(host)
            ? Urls.ParseHttp(
                "http://"
                    + host
                    + "/computeMetadata/v1/instance/service-accounts/default/identity?audience="
                    + Uri.EscapeDataString(Audience ?? "")
                    + "&format=full"
            )
            : null;
        if (url == null)
        {
            throw WorkloadIdentityException.SourceMisconfigured(HostEnv + " is not a host");
        }
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("Metadata-Flavor", "Google");
        return SourceHttp.Utf8(
            await SourceHttp
                .SendAsync(SourceHttp.Metadata, request, Describe(), Describe())
                .ConfigureAwait(false)
        );
    }
}

/// <summary>Requests a managed identity token from Azure VM IMDS (VMs and scale sets).</summary>
internal sealed class AzureSource(string? audience, string? clientId) : TokenSource
{
    private const string ImdsEnv = "AZURE_POD_IDENTITY_AUTHORITY_HOST";
    private const string ImdsDefault = "http://169.254.169.254";

    /// <summary>Set by Azure App Service, Functions and Container Apps, whose managed identity endpoint is not VM IMDS.</summary>
    private const string AppIdentityEnv = "IDENTITY_ENDPOINT";

    internal readonly string? Audience = audience;
    internal readonly string? ClientId = clientId;

    internal override TokenSource WithDefaultAudience(string pool) =>
        string.IsNullOrEmpty(Audience) ? new AzureSource(pool, ClientId) : this;

    internal override string Describe() => "azure source";

    internal override async Task<string> FetchAsync(CancellationToken cancellationToken)
    {
        var overrideHost = Env.Get(ImdsEnv);
        // App Service, Functions and Container Apps have no VM IMDS: without this, the fetch would time out.
        if (overrideHost == null && Env.Get(AppIdentityEnv) != null)
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                AppIdentityEnv
                    + " is set: App Service, Functions and Container Apps"
                    + " are not supported by the azure source; use a callback source"
            );
        }
        var baseUrl = (overrideHost ?? ImdsDefault).TrimEnd('/');
        var url = Urls.ParseHttp(baseUrl + "/metadata/identity/oauth2/token");
        if (url == null)
        {
            throw WorkloadIdentityException.SourceMisconfigured(ImdsEnv + " is not a URL");
        }
        var query = "api-version=2018-02-01&resource=" + Uri.EscapeDataString(Audience ?? "");
        if (!string.IsNullOrEmpty(ClientId))
        {
            query += "&client_id=" + Uri.EscapeDataString(ClientId);
        }
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            new UriBuilder(url) { Query = query, Fragment = "" }.Uri
        );
        request.Headers.TryAddWithoutValidation("Metadata", "true");
        var body = await SourceHttp
            .SendAsync(SourceHttp.Metadata, request, Describe(), Describe())
            .ConfigureAwait(false);
        return SourceHttp.JsonString(body, "access_token")
            ?? throw WorkloadIdentityException.SourceUnavailable(
                Describe() + " response has no access_token"
            );
    }
}

/// <summary>Query string edits that keep the other parameters as they are.</summary>
internal static class Query
{
    /// <summary><paramref name="url"/> with <paramref name="name"/> set to <paramref name="value"/>, replacing any earlier value.</summary>
    internal static Uri Set(Uri url, string name, string value)
    {
        var kept = url
            .Query.TrimStart('?')
            .Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(pair =>
                Uri.UnescapeDataString(pair.Split('=')[0].Replace('+', ' ')) != name
            )
            .ToList();
        kept.Add(Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(value));
        return new UriBuilder(url) { Query = string.Join("&", kept) }.Uri;
    }
}
