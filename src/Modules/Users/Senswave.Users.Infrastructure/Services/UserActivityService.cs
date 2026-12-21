using Microsoft.Extensions.Caching.Memory;
using Senswave.Users.Domain;
using Senswave.Users.Domain.Interfaces;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Infrastructure.Services;

public sealed class UserActivityService(
    IMemoryCache cache,
    ICommandUserRepository repository,
    IOptions<UsersOptions> options,
    TimeProvider timeProvider,
    ILogger<UserActivityService> logger) : IUserActivityService
{
    private const string CacheKeyPrefix = "users:activity:";

    public async Task Track(Guid userId, CancellationToken cancellationToken)
    {
        var key = CacheKeyPrefix + userId;

        if (cache.TryGetValue(key, out _))
            return;

        // Set before the save, so parallel requests of the same user do not all write.
        cache.Set(key, true, TimeSpan.FromMinutes(options.Value.Activity.TrackingIntervalMinutes));

        try
        {
            await repository.MarkActive(userId, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            cache.Remove(key);
            logger.LogWarning(ex, "[User: {userId}] Failed to save user activity.", userId);
        }
    }
}
