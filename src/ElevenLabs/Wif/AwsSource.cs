using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace ElevenLabs.Wif;

/// <summary>
/// Requests a web identity token from STS GetWebIdentityToken, signed with the workload's AWS credentials (env
/// keys, ECS or EKS Pod Identity container credentials, or EC2 instance metadata).
/// </summary>
internal sealed class AwsSource(string? audience) : TokenSource
{
    private const string ImdsDefault = "http://169.254.169.254/";
    private const string EcsRelativeHost = "169.254.170.2";
    private const string StsDurationSeconds = "300";
    private const string ContainerTokenFileEnv = "AWS_CONTAINER_AUTHORIZATION_TOKEN_FILE";
    private const string FormType = "application/x-www-form-urlencoded; charset=utf-8";
    private const string Where = "aws source";

    /// <summary>The ECS and EKS Pod Identity agent addresses, without IPv6 brackets.</summary>
    private static readonly HashSet<string> ContainerHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "169.254.170.2",
        "169.254.170.23",
        "fd00:ec2::23",
    };

    internal readonly string? Audience = audience;

    internal override TokenSource WithDefaultAudience(string pool) =>
        string.IsNullOrEmpty(Audience) ? new AwsSource(pool) : this;

    internal override string Describe() => Where;

    internal sealed record Credentials(string AccessKeyId, string SecretAccessKey, string? SessionToken);

    internal override async Task<string> FetchAsync(CancellationToken cancellationToken)
    {
        RejectIrsa();
        var imds = new Imds(
            Env.GetOr("AWS_EC2_METADATA_SERVICE_ENDPOINT", ImdsDefault).TrimEnd('/') + "/latest/"
        );
        var region = Env.Get("AWS_REGION") ?? Env.Get("AWS_DEFAULT_REGION");
        region ??= await imds.GetAsync("meta-data/placement/region").ConfigureAwait(false);
        var credentials = await ResolveCredentialsAsync(imds).ConfigureAwait(false);
        var endpoint = Urls.ParseHttp(
            Env.GetOr("AWS_ENDPOINT_URL_STS", "https://sts." + region + ".amazonaws.com")
        );
        if (endpoint == null || !Urls.IsHttpsOrLoopback(endpoint))
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                "AWS_ENDPOINT_URL_STS must be https (plain http only on loopback)"
            );
        }
        // Sign() signs an empty query, so a query here would only produce a signature STS rejects.
        if (endpoint.Query.Length > 0)
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                "AWS_ENDPOINT_URL_STS must not have a query"
            );
        }
        var body = Encoding.UTF8.GetBytes(
            "Action=GetWebIdentityToken&Version=2011-06-15&Audience.member.1="
                + Uri.EscapeDataString(Audience ?? "")
                + "&SigningAlgorithm=RS256&DurationSeconds="
                + StsDurationSeconds
        );
        var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new ByteArrayContent(body),
        };
        request.Content.Headers.TryAddWithoutValidation("Content-Type", FormType);
        Sign(request, endpoint, body, credentials, region, DateTimeOffset.UtcNow);
        return WebIdentityToken(
            await SourceHttp
                .SendAsync(SourceHttp.Internet, request, Where, "STS")
                .ConfigureAwait(false)
        );
    }

    internal static string WebIdentityToken(byte[] answer)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
        };
        var parsed = false;
        try
        {
            using var reader = XmlReader.Create(new MemoryStream(answer), settings);
            while (reader.Read())
            {
                parsed = true;
                if (reader.NodeType == XmlNodeType.Element && reader.LocalName == "WebIdentityToken")
                {
                    var value = reader.ReadElementContentAsString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        return value;
                    }
                }
            }
        }
        catch (XmlException) when (parsed)
        {
            // falls through to the missing-token error
        }
        catch (XmlException)
        {
            throw WorkloadIdentityException.SourceUnavailable("STS response is not XML");
        }
        if (!parsed)
        {
            throw WorkloadIdentityException.SourceUnavailable("STS response is not XML");
        }
        throw WorkloadIdentityException.SourceUnavailable("STS response has no WebIdentityToken");
    }

    /// <summary>EC2 instance metadata, IMDSv2 only; the session token is fetched on first use.</summary>
    private sealed class Imds(string baseUrl)
    {
        private string? _token;

        private Uri Url(string path) =>
            Urls.ParseHttp(baseUrl + path)
            ?? throw WorkloadIdentityException.SourceMisconfigured(
                "AWS_EC2_METADATA_SERVICE_ENDPOINT is not a URL"
            );

        internal async Task<string> GetAsync(string path)
        {
            if (_token == null)
            {
                var put = new HttpRequestMessage(HttpMethod.Put, Url("api/token"))
                {
                    Content = new ByteArrayContent([]),
                };
                put.Headers.TryAddWithoutValidation("X-aws-ec2-metadata-token-ttl-seconds", "300");
                _token = SourceHttp.Utf8(
                    await SourceHttp
                        .SendAsync(SourceHttp.Metadata, put, Where, "IMDS session token request")
                        .ConfigureAwait(false)
                );
            }
            var request = new HttpRequestMessage(HttpMethod.Get, Url(path));
            request.Headers.TryAddWithoutValidation("X-aws-ec2-metadata-token", _token);
            return SourceHttp
                .Utf8(
                    await SourceHttp
                        .SendAsync(SourceHttp.Metadata, request, Where, "IMDS " + path)
                        .ConfigureAwait(false)
                )
                .Trim();
        }
    }

    private static async Task<Credentials> ResolveCredentialsAsync(Imds imds)
    {
        var keyId = Env.Get("AWS_ACCESS_KEY_ID");
        var secret = Env.Get("AWS_SECRET_ACCESS_KEY");
        if (keyId != null && secret != null)
        {
            return new Credentials(keyId, secret, Env.Get("AWS_SESSION_TOKEN"));
        }

        var fullUri = Env.Get("AWS_CONTAINER_CREDENTIALS_FULL_URI");
        var relativeUri = Env.Get("AWS_CONTAINER_CREDENTIALS_RELATIVE_URI");
        if (fullUri != null || relativeUri != null)
        {
            var target =
                fullUri != null ? RequireContainerUri(fullUri) : ContainerRelativeUrl(relativeUri!);
            var authorization = ContainerAuthorization();
            var request = new HttpRequestMessage(HttpMethod.Get, target);
            if (authorization != null)
            {
                request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }
            var body = await SourceHttp
                .SendAsync(SourceHttp.Metadata, request, Where, "ECS credentials endpoint")
                .ConfigureAwait(false);
            return ParseCredentials(body, "ECS credentials");
        }

        var roles = await imds.GetAsync("meta-data/iam/security-credentials/").ConfigureAwait(false);
        var newline = roles.IndexOf('\n');
        var role = (newline >= 0 ? roles.Substring(0, newline) : roles).Trim();
        if (role.Length == 0)
        {
            throw WorkloadIdentityException.SourceUnavailable("IMDS lists no instance role");
        }
        var answer = await imds
            .GetAsync("meta-data/iam/security-credentials/" + role)
            .ConfigureAwait(false);
        return ParseCredentials(Encoding.UTF8.GetBytes(answer), "IMDS credentials");
    }

    /// <summary>
    /// Fails on an IRSA pod with no other credentials: IMDS would sign as the node role, which every pod on the
    /// node shares, so fail instead of quietly using a different identity.
    /// </summary>
    internal static void RejectIrsa()
    {
        var hasOther =
            (Env.Get("AWS_ACCESS_KEY_ID") != null && Env.Get("AWS_SECRET_ACCESS_KEY") != null)
            || Env.Get("AWS_CONTAINER_CREDENTIALS_FULL_URI") != null
            || Env.Get("AWS_CONTAINER_CREDENTIALS_RELATIVE_URI") != null;
        if (Env.Get("AWS_WEB_IDENTITY_TOKEN_FILE") != null && !hasOther)
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                "AWS_WEB_IDENTITY_TOKEN_FILE is set: IRSA is not supported by the aws source;"
                    + " use a file source on that token file"
            );
        }
    }

    /// <summary>
    /// The AWS SDKs' rule for a full container credentials URI: https, or http to loopback or to the ECS and
    /// EKS Pod Identity agent addresses, so the authorization token never crosses a network in clear.
    /// </summary>
    internal static Uri RequireContainerUri(string uri)
    {
        var url = Urls.ParseHttp(uri);
        var ok =
            url != null
            && (
                url.Scheme == "https"
                || Urls.IsLoopback(url.Host)
                || ContainerHosts.Contains(Urls.Unbracket(url.Host))
            );
        if (!ok)
        {
            throw WorkloadIdentityException.SourceMisconfigured(
                "AWS_CONTAINER_CREDENTIALS_FULL_URI must be https, loopback, or an ECS or EKS container address"
            );
        }
        return url!;
    }

    /// <summary>The ECS agent URL for a relative URI, which must be a path: anything else could move the host.</summary>
    internal static Uri ContainerRelativeUrl(string relative)
    {
        var fail = WorkloadIdentityException.SourceMisconfigured(
            "AWS_CONTAINER_CREDENTIALS_RELATIVE_URI must be a path starting with /"
        );
        if (!relative.StartsWith("/"))
        {
            throw fail;
        }
        var url = Urls.ParseHttp("http://" + EcsRelativeHost + relative);
        if (
            url == null
            || url.Host != EcsRelativeHost
            || url.Port != 80
            || url.UserInfo.Length > 0
        )
        {
            throw fail;
        }
        return url;
    }

    /// <summary>Reads AWS_CONTAINER_AUTHORIZATION_TOKEN_FILE (EKS Pod Identity) first, as the AWS SDKs do.</summary>
    internal static string? ContainerAuthorization()
    {
        var file = Env.Get(ContainerTokenFileEnv);
        if (file == null)
        {
            return Env.Get("AWS_CONTAINER_AUTHORIZATION_TOKEN");
        }
        byte[] data;
        try
        {
            data = Files.ReadAtMost(file, SourceHttp.MaxSourceTokenBytes + 1);
        }
        catch (Exception e)
        {
            throw WorkloadIdentityException.SourceUnavailable(
                ContainerTokenFileEnv + " " + file + ": " + Files.Reason(e)
            );
        }
        if (data.Length > SourceHttp.MaxSourceTokenBytes)
        {
            throw WorkloadIdentityException.SourceUnavailable(ContainerTokenFileEnv + " is over 16 KB");
        }
        var token = SourceHttp.Utf8(data).Trim();
        if (token.Length == 0)
        {
            throw WorkloadIdentityException.SourceUnavailable(ContainerTokenFileEnv + " is empty");
        }
        return token;
    }

    private static Credentials ParseCredentials(byte[] body, string where)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var keyId = Text(root, "AccessKeyId");
            var secret = Text(root, "SecretAccessKey");
            if (keyId != null && secret != null)
            {
                return new Credentials(keyId, secret, Text(root, "Token"));
            }
        }
        catch (JsonException)
        {
            // falls through to the malformed error
        }
        throw WorkloadIdentityException.SourceUnavailable(where + " response is malformed");
    }

    private static string? Text(JsonElement node, string field) =>
        node.ValueKind == JsonValueKind.Object
        && node.TryGetProperty(field, out var value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString() is { Length: > 0 } text
            ? text
            : null;

    /// <summary>Signs an STS POST with SigV4. It uses wall-clock time, never the WIF test clock.</summary>
    internal static void Sign(
        HttpRequestMessage request,
        Uri endpoint,
        byte[] body,
        Credentials credentials,
        string region,
        DateTimeOffset at
    )
    {
        var amzDate = at.UtcDateTime.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);
        var date = amzDate.Substring(0, 8);
        var headers = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["content-type"] = FormType,
            ["host"] = HostHeader(endpoint),
            ["x-amz-date"] = amzDate,
        };
        if (credentials.SessionToken != null)
        {
            headers["x-amz-security-token"] = credentials.SessionToken;
        }
        var canonicalHeaders = new StringBuilder();
        foreach (var header in headers)
        {
            canonicalHeaders
                .Append(header.Key)
                .Append(':')
                .Append(
                    global::System.Text.RegularExpressions.Regex.Replace(
                        header.Value.Trim(),
                        @"\s+",
                        " "
                    )
                )
                .Append('\n');
        }
        var signedHeaders = string.Join(";", headers.Keys);
        var canonicalRequest = string.Join(
            "\n",
            "POST",
            endpoint.AbsolutePath,
            "",
            canonicalHeaders.ToString(),
            signedHeaders,
            Hex(Sha256(body))
        );
        var scope = date + "/" + region + "/sts/aws4_request";
        var stringToSign = string.Join(
            "\n",
            "AWS4-HMAC-SHA256",
            amzDate,
            scope,
            Hex(Sha256(Encoding.UTF8.GetBytes(canonicalRequest)))
        );
        var key = Encoding.UTF8.GetBytes("AWS4" + credentials.SecretAccessKey);
        foreach (var part in new[] { date, region, "sts", "aws4_request" })
        {
            key = Hmac(key, part);
        }
        var signature = Hex(Hmac(key, stringToSign));
        // HttpClient sends Host and Content-Type itself, with the values signed above.
        request.Headers.TryAddWithoutValidation("x-amz-date", amzDate);
        if (credentials.SessionToken != null)
        {
            request.Headers.TryAddWithoutValidation("x-amz-security-token", credentials.SessionToken);
        }
        request.Headers.TryAddWithoutValidation(
            "Authorization",
            "AWS4-HMAC-SHA256 Credential="
                + credentials.AccessKeyId
                + "/"
                + scope
                + ", SignedHeaders="
                + signedHeaders
                + ", Signature="
                + signature
        );
    }

    /// <summary>The Host header HttpClient sends: the port only when it is not the scheme's default.</summary>
    internal static string HostHeader(Uri url) =>
        url.IsDefaultPort ? url.Host : url.Host + ":" + url.Port.ToString(CultureInfo.InvariantCulture);

    private static byte[] Sha256(byte[] data)
    {
        using var sha = SHA256.Create();
        return sha.ComputeHash(data);
    }

    private static byte[] Hmac(byte[] key, string data)
    {
        using var hmac = new HMACSHA256(key);
        return hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
    }

    private static string Hex(byte[] data)
    {
        var output = new StringBuilder(data.Length * 2);
        foreach (var b in data)
        {
            output.Append(b.ToString("x2", CultureInfo.InvariantCulture));
        }
        return output.ToString();
    }
}
