using Microsoft.Extensions.Options;
using Senswave.Abstractions.Resulting;
using System.Collections.Concurrent;

namespace Senswave.LiveUpdates.Api.Services.RateLimiter;

public class RateLimitingService(
    IOptions<LiveUpdatesOptions> options,
    ILogger<RateLimitingService> logger) : IRateLimiterService
{
    private ConcurrentDictionary<string, ConcurrentQueue<DateTime>> Connections { get; } = new();

    public Task<Result> RateLimitingAllowsToWork(string connectionId)
    {
        var now = DateTime.UtcNow;

        var timeWindow = TimeSpan.FromSeconds(options.Value.RateLimiter.ReplenishmentPeriodSeconds);
        var maxTokens = options.Value.RateLimiter.TokensPerPeriod;

        var timestamps = Connections.GetOrAdd(connectionId, _ => new ConcurrentQueue<DateTime>());

        lock (timestamps)
        {
            while (timestamps.TryPeek(out var timestamp) && (now - timestamp) > timeWindow)
            {
                timestamps.TryDequeue(out _);
            }

            if (timestamps.Count >= maxTokens)
            {
                logger.LogWarning("[Connection: {connectionId}] Rate limit exceeded. Current tokens: {currentTokens}, Max tokens: {maxTokens}",
                    connectionId, timestamps.Count, maxTokens);
                return Task.FromResult(Result.Failure(RateLimiterErrors.TooManyRequests));
            }

            timestamps.Enqueue(now);
        }

        return Task.FromResult(Result.Success());
    }
}

