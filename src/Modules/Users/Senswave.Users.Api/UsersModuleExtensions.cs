using Asp.Versioning;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Api;

public static class UsersModuleExtensions
{
    public static IEndpointRouteBuilder UseAuthEndpoints(this IEndpointRouteBuilder endpoints, string rateLimiterPolicy)
    {
        endpoints.MapGroup("api/v1/auth")
            .WithApiVersionSet(endpoints.NewApiVersionSet()
                .HasApiVersion(new ApiVersion(1))
                .Build())
            .WithTags(UsersModule.AuthorizationTag)
            .RequireRateLimiting(rateLimiterPolicy)
            .MapIdentityApi<User>()
            .MapToApiVersion(1);

        return endpoints;
    }
}
