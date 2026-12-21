using Microsoft.AspNetCore.Http;
using Senswave.Abstractions.Contexts;
using Senswave.Users.Domain.Interfaces;

namespace Senswave.Users.Infrastructure.Middlewares;

/// <summary>
/// Saves the last activity of a signed-in user. Runs after authentication.
/// </summary>
public class UserActivityMiddleware(
    IRequestContext requestContext,
    IUserActivityService activityService) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var userId = requestContext.UserId;

        if (userId != Guid.Empty)
            await activityService.Track(userId, context.RequestAborted);

        await next(context);
    }
}
