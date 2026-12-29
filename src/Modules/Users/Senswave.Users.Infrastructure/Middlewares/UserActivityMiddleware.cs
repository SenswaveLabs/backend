using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Senswave.Abstractions.Contexts;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Infrastructure.Middlewares;

/// <summary>
/// Saves when a signed-in user was last active, at most once per <see cref="SaveInterval"/>. A failed
/// save is only logged, so it never fails the request.
/// </summary>
public class UserActivityMiddleware(
    IRequestContext requestContext,
    IMemoryCache cache,
    ICommandUserRepository repository,
    TimeProvider timeProvider,
    ILogger<UserActivityMiddleware> logger) : IMiddleware
{
    private static readonly TimeSpan SaveInterval = TimeSpan.FromMinutes(10);

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var userId = requestContext.UserId;

        if (userId != Guid.Empty)
            await SaveActivity(userId, context.RequestAborted);

        await next(context);
    }

    private async Task SaveActivity(Guid userId, CancellationToken cancellationToken)
    {
        var key = $"users:activity:{userId}";

        if (cache.TryGetValue(key, out _))
            return;

        // Set before the save, so parallel requests of the same user do not all write.
        cache.Set(key, true, SaveInterval);

        try
        {
            await repository.MarkActive(userId, timeProvider.GetUtcNow().UtcDateTime, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            cache.Remove(key);
            logger.LogWarning(ex, "[UserId: {UserId}] Failed to save user activity.", userId);
        }
    }
}
