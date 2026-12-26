using Asp.Versioning;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Api;

public static class UsersModuleExtensions
{
    public static IEndpointRouteBuilder UseIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("api/v1/auth")
            .WithApiVersionSet(endpoints.NewApiVersionSet()
                .HasApiVersion(new ApiVersion(1))
                .Build())
            .WithTags(UsersModule.AuthorizationTag)
            .MapIdentityApi<User>()
            .MapToApiVersion(1);

        return endpoints;
    }
}
