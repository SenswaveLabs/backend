using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Infrastructure;

public static class UserExtensions
{
    public static void AddUsersInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<UserContext>();

        services.AddIdentity<User, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<UserContext>()
            .AddApiEndpoints()
            .AddDefaultTokenProviders();
    }
}
