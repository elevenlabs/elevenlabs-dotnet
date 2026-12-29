using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ElevenLabs.Wif;

/// <summary>Environment lookups for WIF; tests replace <see cref="Lookup"/>.</summary>
internal static class Env
{
    internal static Func<string, string?> Lookup = global::System.Environment.GetEnvironmentVariable;

    /// <summary>The variable's value, or null when it is unset or empty.</summary>
    internal static string? Get(string name)
    {
        var value = Lookup(name);
        return string.IsNullOrEmpty(value) ? null : value;
    }

    internal static string GetOr(string name, string fallback) => Get(name) ?? fallback;
}

/// <summary>URL rules shared by the sources, the exchange and the request handler.</summary>
internal static class Urls
{
    private static readonly Regex Ipv4 = new(@"^[0-9]{1,3}(\.[0-9]{1,3}){3}$");

    /// <summary>localhost or a loopback IP literal; never resolves a name.</summary>
    internal static bool IsLoopback(string host)
    {
        var h = Unbracket(host);
        if (h.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        if (!Ipv4.IsMatch(h) && h.IndexOf(':') < 0)
        {
            return false;
        }
        return IPAddress.TryParse(h, out var ip) && IPAddress.IsLoopback(ip);
    }

    internal static string Unbracket(string host) =>
        host.StartsWith("[") && host.EndsWith("]") ? host.Substring(1, host.Length - 2) : host;

    /// <summary>http or https, with ws and wss counted as their HTTP schemes.</summary>
    internal static string? HttpScheme(Uri uri) =>
        uri.Scheme switch
        {
            "https" or "wss" => "https",
            "http" or "ws" => "http",
            _ => null,
        };

    /// <summary>Plain http is allowed only on loopback, so the conformance harness can run.</summary>
    internal static bool IsHttpsOrLoopback(Uri? uri)
    {
        if (uri == null || !uri.IsAbsoluteUri)
        {
            return false;
        }
        var scheme = HttpScheme(uri);
        return scheme == "https" || (scheme == "http" && IsLoopback(uri.Host));
    }

    /// <summary>An absolute http(s) URL, or null.</summary>
    internal static Uri? ParseHttp(string? raw) =>
        raw != null
        && Uri.TryCreate(raw, UriKind.Absolute, out var uri)
        && (uri.Scheme == "http" || uri.Scheme == "https")
        && uri.Host.Length > 0
            ? uri
            : null;

    internal static Uri RequireHttpsOrLoopback(string? raw, string what)
    {
        var uri = ParseHttp(raw);
        if (uri == null || !IsHttpsOrLoopback(uri))
        {
            throw WorkloadIdentityException.ConfigInvalid(
                what + " must be https (plain http only on loopback)"
            );
        }
        return uri;
    }

    /// <summary>Same scheme (ws and wss as http and https), host and port.</summary>
    internal static bool SameOrigin(Uri a, Uri b) =>
        HttpScheme(a) is { } scheme
        && scheme == HttpScheme(b)
        && string.Equals(a.Host, b.Host, StringComparison.OrdinalIgnoreCase)
        && a.Port == b.Port;
}

/// <summary>
/// Seconds on the WIF clock, or the test clock file when ELEVENLABS_TEST_CLOCK_PATH is set. Time since a
/// baseline is the larger of the monotonic and wall-clock times since it: the monotonic clock stops while
/// the host is suspended, and the wall clock can be set back, so either alone could make a token look
/// younger. Measuring from a baseline, not from the last reading, keeps the wall clock's millisecond
/// rounding from adding up on frequent reads.
/// </summary>
internal static class WifClock
{
    internal const string TestClockEnv = "ELEVENLABS_TEST_CLOCK_PATH";

    /// <summary>The clocks may disagree by this much before the baseline moves: a suspend, or the wall clock was set.</summary>
    internal const double ResyncSeconds = 1.0;

    // Tests replace these.
    internal static Func<long> NanoTime = () =>
        (long)(Stopwatch.GetTimestamp() * (1e9 / Stopwatch.Frequency));
    internal static Func<long> WallMillis = () => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private static readonly object Gate = new();
    private static bool _started;
    private static double _baseMonotonic;
    private static double _baseWall;
    private static double _baseValue;
    private static double _lastValue;

    internal static bool TestClockActive => Env.Get(TestClockEnv) != null;

    internal static double Now()
    {
        var path = Env.Get(TestClockEnv);
        if (path == null)
        {
            return SuspendAwareNow();
        }
        string text;
        try
        {
            text = File.ReadAllText(path).Trim();
        }
        catch (Exception e)
        {
            throw WorkloadIdentityException.ConfigInvalid(
                "test clock " + path + " is unreadable (" + Files.Reason(e) + ")"
            );
        }
        if (
            !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || double.IsNaN(value)
            || double.IsInfinity(value)
        )
        {
            throw WorkloadIdentityException.ConfigInvalid("test clock " + path + " is not a number");
        }
        return value;
    }

    internal static double SuspendAwareNow()
    {
        lock (Gate)
        {
            var monotonic = NanoTime() / 1e9;
            var wall = WallMillis() / 1e3;
            if (!_started)
            {
                _started = true;
                _baseMonotonic = monotonic;
                _baseWall = wall;
                _baseValue = monotonic;
                _lastValue = monotonic;
                return monotonic;
            }
            var sinceMonotonic = monotonic - _baseMonotonic;
            var sinceWall = wall - _baseWall;
            var value = Math.Max(
                _baseValue + Math.Max(Math.Max(sinceMonotonic, sinceWall), 0),
                _lastValue
            );
            if (Math.Abs(sinceWall - sinceMonotonic) > ResyncSeconds)
            {
                _baseMonotonic = monotonic;
                _baseWall = wall;
                _baseValue = value;
            }
            _lastValue = value;
            return value;
        }
    }

    /// <summary>Forgets the last reading; tests only.</summary>
    internal static void Reset()
    {
        lock (Gate)
        {
            _started = false;
        }
    }
}

/// <summary>Bounded reads and path-free failure reasons.</summary>
internal static class Files
{
    /// <summary>Up to <paramref name="limit"/> bytes; a longer stream is cut off there.</summary>
    internal static byte[] ReadAtMost(Stream input, int limit)
    {
        using var output = new MemoryStream();
        var buffer = new byte[8192];
        var total = 0;
        int n;
        while (total < limit && (n = input.Read(buffer, 0, Math.Min(buffer.Length, limit - total))) > 0)
        {
            output.Write(buffer, 0, n);
            total += n;
        }
        return output.ToArray();
    }

    internal static async Task<byte[]> ReadAtMostAsync(
        Stream input,
        int limit,
        CancellationToken cancellationToken
    )
    {
        using var output = new MemoryStream();
        var buffer = new byte[8192];
        var total = 0;
        int n;
        while (
            total < limit
            && (
                n = await input
                    .ReadAsync(buffer, 0, Math.Min(buffer.Length, limit - total), cancellationToken)
                    .ConfigureAwait(false)
            ) > 0
        )
        {
            output.Write(buffer, 0, n);
            total += n;
        }
        return output.ToArray();
    }

    internal static byte[] ReadAtMost(string path, int limit)
    {
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        return ReadAtMost(input, limit);
    }

    /// <summary>A file error's reason without the path, which the message already names.</summary>
    internal static string Reason(Exception e) =>
        e switch
        {
            FileNotFoundException or DirectoryNotFoundException => "no such file or directory",
            UnauthorizedAccessException => "permission denied",
            _ => "unreadable",
        };
}

/// <summary>HTTP for the built-in sources, and the checks every source token gets.</summary>
/// <summary>The HttpClients ClientOptions creates itself, as opposed to one the caller passed.</summary>
internal static class DefaultHttpClients
{
    private static readonly ConditionalWeakTable<HttpClient, object> Marked = new();

    internal static HttpClient Mark(HttpClient client)
    {
        Marked.Add(client, Marked);
        return client;
    }

    internal static bool IsDefault(HttpClient client) => Marked.TryGetValue(client, out _);
}

internal static class SourceHttp
{
    internal const int MaxSourceTokenBytes = 16 * 1024;
    internal const int MaxSourceAnswerBytes = 64 * 1024;
    internal static readonly TimeSpan SourceRequestTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Reaches GitHub and STS, which may sit behind the proxy a locked-down network needs: the default proxy
    /// settings (HTTPS_PROXY, HTTP_PROXY, NO_PROXY) apply. Neither client follows redirects: a source answer is
    /// the endpoint's own or nothing.
    /// </summary>
    internal static readonly HttpClientHandler InternetHandler = new() { AllowAutoRedirect = false };

    /// <summary>
    /// Reaches link-local metadata and container credential endpoints, which a proxy cannot reach: one in the
    /// same cloud would answer with its own instance's identity.
    /// </summary>
    internal static readonly HttpClientHandler MetadataHandler = new()
    {
        AllowAutoRedirect = false,
        UseProxy = false,
    };

    internal static readonly HttpClient Internet = new(InternetHandler)
    {
        Timeout = SourceRequestTimeout,
    };
    internal static readonly HttpClient Metadata = new(MetadataHandler)
    {
        Timeout = SourceRequestTimeout,
    };

    /// <summary>The body of a 200, cut off at 64 KB; <paramref name="what"/> names the endpoint in errors.</summary>
    internal static async Task<byte[]> SendAsync(
        HttpClient client,
        HttpRequestMessage request,
        string where,
        string what
    )
    {
        // Headers first, so the 64 KB cap applies as the body is read; one deadline covers both steps.
        using var timeout = new CancellationTokenSource(SourceRequestTimeout);
        try
        {
            using var response = await client
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token)
                .ConfigureAwait(false);
            if ((int)response.StatusCode != 200)
            {
                throw WorkloadIdentityException.SourceUnavailable(
                    what + " answered HTTP " + (int)response.StatusCode
                );
            }
            using var body = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            return await Files
                .ReadAtMostAsync(body, MaxSourceAnswerBytes, timeout.Token)
                .ConfigureAwait(false);
        }
        catch (WorkloadIdentityException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw RequestFailed(where, e);
        }
        finally
        {
            request.Dispose();
        }
    }

    /// <summary>Names the kind of failure only: transport errors carry URLs, which must not reach messages.</summary>
    internal static WorkloadIdentityException RequestFailed(string where, Exception e) =>
        WorkloadIdentityException.SourceUnavailable(
            where + (e is OperationCanceledException ? ": timed out" : ": request failed")
        );

    /// <summary>The string field of a JSON object, or null.</summary>
    internal static string? JsonString(byte[] body, string field)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return
                document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty(field, out var value)
                && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    internal static string Utf8(byte[] data) => Encoding.UTF8.GetString(data);

    /// <summary>Trims and checks the value is one compact JWS under 16 KB, without quoting it on failure.</summary>
    internal static string CheckJws(string where, string value)
    {
        var token = value.Trim();
        if (Encoding.UTF8.GetByteCount(token) > MaxSourceTokenBytes)
        {
            throw WorkloadIdentityException.SourceUnavailable(where + " returned a token over 16 KB");
        }
        var parts = token.Split('.');
        if (parts.Length != 3 || !parts.All(IsBase64Url))
        {
            throw WorkloadIdentityException.SourceUnavailable(where + " did not return a single JWS");
        }
        return token;
    }

    private static bool IsBase64Url(string part)
    {
        if (part.Length == 0 || part.Length % 4 == 1)
        {
            return false;
        }
        foreach (var c in part)
        {
            var ok =
                (c >= 'A' && c <= 'Z')
                || (c >= 'a' && c <= 'z')
                || (c >= '0' && c <= '9')
                || c == '-'
                || c == '_';
            if (!ok)
            {
                return false;
            }
        }
        return Base64UrlDecode(part) != null;
    }

    internal static byte[]? Base64UrlDecode(string part)
    {
        var s = part.TrimEnd('=').Replace('-', '+').Replace('_', '/');
        s += (s.Length % 4) switch
        {
            2 => "==",
            3 => "=",
            _ => "",
        };
        try
        {
            return Convert.FromBase64String(s);
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
