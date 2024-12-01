using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Api;

public static class UsersModuleExtensions
{
    public static IEndpointRouteBuilder UseAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGroup("api/auth")
            .MapIdentityApi<User>();

        return endpoints;
    }
}
