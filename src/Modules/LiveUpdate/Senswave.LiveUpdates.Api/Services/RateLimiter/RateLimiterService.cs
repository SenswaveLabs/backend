using Microsoft.Extensions.Options;
using Senswave.Abstractions.Resulting;
using System.Collections.Concurrent;

namespace Senswave.LiveUpdates.Api.Services.RateLimiter;

public class RateLimitingService(IOptions<LiveUpdatesOptions> options) : IRateLimiterService
{
    private Dictionary<string, ConcurrentQueue<DateTime>> Connections { get; } = [];

    public Task<Result> RateLimitingAllowsToWork(string connectionId)
    {
        var now = DateTime.UtcNow;
        
        var timeWindow = TimeSpan.FromSeconds(options.Value.RateLimiter.ReplenishmentPeriodSeconds);
        var maxTokens = options.Value.RateLimiter.TokensPerPeriod;

        if (!Connections.ContainsKey(connectionId))
        {
            var newQueue = new ConcurrentQueue<DateTime>();
            var added = Connections.TryAdd(connectionId, newQueue);

            if (added)
            {
                newQueue.Enqueue(now);
                return Task.FromResult(Result.Success());
            }
        }

        if(!Connections.TryGetValue(connectionId, out var timestamps))
            return Task.FromResult(Result.Failure(RateLimiterErrors.ConnectionNotFound));
        
        while (timestamps.TryPeek(out var timestamp) && (now - timestamp) > timeWindow)
            timestamps.TryDequeue(out _);
        
        lock (timestamps)
        {
            if (timestamps.Count >= maxTokens)
            {
                return Task.FromResult(Result.Failure(RateLimiterErrors.TooManyRequests));
            }

            timestamps.Enqueue(now);
        }

        return Task.FromResult(Result.Success());
    }
}
