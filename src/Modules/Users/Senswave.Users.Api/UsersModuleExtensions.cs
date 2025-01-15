using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Api;

public static class UsersModuleExtensions
{
    public static IEndpointRouteBuilder UseAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("api/v1/auth")
            .WithTags(UsersModule.AuthorizationTag)
            .MapIdentityApi<User>();

        return endpoints;
    }
}
