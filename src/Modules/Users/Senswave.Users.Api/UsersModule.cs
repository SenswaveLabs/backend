using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Users.Domain.Entity;
using Microsoft.AspNetCore.Routing;
using Senswave.Users.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;
using Senswave.Users.Infrastructure;
using Senswave.Homes.Application;
using Senswave.Abstractions.Persistence;

namespace Senswave.Users.Api;

public class UsersModule : ISenswaveModule
{
    public string Name => "User";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IdentityOptions>(options =>
        {
            // Password settings.
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;

            // Lockout settings.
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings.
            options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
            options.User.RequireUniqueEmail = true;

            // SignIn settings.
            options.SignIn.RequireConfirmedEmail = true;
        });

        services.AddAuthorizationBuilder()
            .AddPolicy(RoleTypes.User.Policy, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.AddAuthenticationSchemes(IdentityConstants.BearerScheme);
                    policy.RequireRole([RoleTypes.User.Policy]);
                })
            .AddPolicy(RoleTypes.Admin.Policy, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.AddAuthenticationSchemes(IdentityConstants.BearerScheme);
                    policy.RequireRole([RoleTypes.Admin.Policy]);
                });

        services.AddAuthentication()
            .AddBearerToken(IdentityConstants.BearerScheme);

        services.AddTransient<IDatabaseInitializer, RoleInitializer>();

        services.AddUsersApplication()
            .AddUsersInfrastructure(configuration);
    }

    public void Use(IApplicationBuilder app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapGroup("api/auth")
                .MapIdentityApi<User>();
        });
    }
}
