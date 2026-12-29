using Microsoft.Extensions.Logging;

namespace ElevenLabs.Wif;

/// <summary>Holds one base URL's access token in memory and refreshes it lazily. Safe for concurrent use.</summary>
internal sealed class TokenManager(Exchanger exchanger, ILogger logger)
{
    internal const double MaxRefreshMargin = 300.0;
    internal const double HardFloor = 10.0;

    private readonly object _gate = new();
    private int _testClockWarned;
    private string? _token;
    private double _expiresAt;
    private double _lifetime;

    /// <summary>The refresh every caller that needs a token waits on; completes with its error, or null.</summary>
    private Task<WorkloadIdentityException?>? _flight;

    internal Exchanger Exchanger => exchanger;

    /// <summary>
    /// A token, refreshed inside the refresh margin. Every caller waits on the one in-flight refresh;
    /// <paramref name="cancellationToken"/> ends only this caller's wait, never the shared refresh.
    /// </summary>
    internal async Task<string> GetAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            Task<WorkloadIdentityException?> flight;
            var now = Now();
            lock (_gate)
            {
                var margin = Math.Max(Math.Min(MaxRefreshMargin, _lifetime / 2), HardFloor);
                if (_token != null && _expiresAt - now >= margin)
                {
                    return _token;
                }
                // The refresh clears _flight under this lock, so it can't finish before it is stored.
                _flight ??= Task.Run(RefreshAsync);
                flight = _flight;
            }
            var error = await WaitAsync(flight, cancellationToken).ConfigureAwait(false);
            var (token, left) = Current(Now());
            if (error == null)
            {
                // Any unexpired token right after a refresh, even one shorter than the margin or floor; it is
                // gone only if another call dropped it after a 401 meanwhile, and then we go again.
                if (token != null && left > 0)
                {
                    return token;
                }
                continue;
            }
            if (token != null && left > HardFloor)
            {
                return token; // Soft failure: the old token is still good for a while.
            }
            throw error;
        }
    }

    private static async Task<WorkloadIdentityException?> WaitAsync(
        Task<WorkloadIdentityException?> flight,
        CancellationToken cancellationToken
    )
    {
        if (!cancellationToken.CanBeCanceled || flight.IsCompleted)
        {
            return await flight.ConfigureAwait(false);
        }
        var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using (cancellationToken.Register(() => cancelled.TrySetResult(true)))
        {
            if (await Task.WhenAny(flight, cancelled.Task).ConfigureAwait(false) != flight)
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }
        return await flight.ConfigureAwait(false);
    }

    /// <summary>Drops the cached token, but only if it is still the one that was rejected.</summary>
    internal void Invalidate(string? rejected)
    {
        lock (_gate)
        {
            if (rejected != null && rejected == _token)
            {
                _token = null;
            }
        }
    }

    private (string? Token, double Left) Current(double now)
    {
        lock (_gate)
        {
            return _token == null ? (null, 0) : (_token, _expiresAt - now);
        }
    }

    private double Now()
    {
        if (WifClock.TestClockActive && Interlocked.Exchange(ref _testClockWarned, 1) == 0)
        {
            logger.LogWarning(
                "ElevenLabs WIF test clock active: token expiry follows {Env}, not real time",
                WifClock.TestClockEnv
            );
        }
        return WifClock.Now();
    }

    /// <summary>Never throws: the outcome is the returned error, or null.</summary>
    private async Task<WorkloadIdentityException?> RefreshAsync()
    {
        try
        {
            var result = await exchanger.ExchangeAsync().ConfigureAwait(false);
            // A token that lapsed while its answer was in flight would only start another exchange, and the
            // next would likely fare no better.
            if (result.SentAt + result.ExpiresIn <= WifClock.Now())
            {
                throw WorkloadIdentityException.ExchangeUnavailable(
                    "the issued token expired before it could be used"
                );
            }
            lock (_gate)
            {
                _token = result.AccessToken;
                _expiresAt = result.SentAt + result.ExpiresIn;
                _lifetime = result.ExpiresIn;
            }
            logger.LogDebug(
                "ElevenLabs WIF exchange succeeded: scope={Scope} expires_in={ExpiresIn}",
                result.Scope,
                (long)result.ExpiresIn
            );
            return null;
        }
        catch (Exception e)
        {
            var error =
                e as WorkloadIdentityException
                ?? WorkloadIdentityException.ExchangeUnavailable("unexpected " + e.GetType().Name);
            try
            {
                if (Current(WifClock.Now()) is { Token: not null, Left: > HardFloor })
                {
                    logger.LogWarning(
                        "ElevenLabs WIF token refresh failed ({Category}); using the current token",
                        error.CategoryName
                    );
                }
            }
            catch (WorkloadIdentityException)
            {
                // the caller reads the clock again and reports it
            }
            return error;
        }
        finally
        {
            lock (_gate)
            {
                _flight = null;
            }
        }
    }
}
