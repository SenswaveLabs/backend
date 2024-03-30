using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Modules;
using Senswave.Users.Domain;
using Senswave.Users.Domain.Entity;
using Senswave.Infrastructure.Extensions;
using Microsoft.AspNetCore.Routing;
using Senswave.Abstractions.Persistence;
using Senswave.Users.Domain.ValueObjects;
using Microsoft.Extensions.Configuration;

namespace Senswave.Users.Application;

public class UserModule : IModule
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
        });

        services.AddModulePostgresDbContext<UserContext>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(RoleTypes.User.Policy,
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.AddAuthenticationSchemes(IdentityConstants.BearerScheme);
                    policy.RequireRole([RoleTypes.User.Policy]);
                });

            options.AddPolicy(RoleTypes.Admin.Policy,
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.AddAuthenticationSchemes(IdentityConstants.BearerScheme);
                    policy.RequireRole([RoleTypes.Admin.Policy]);
                });
        });

        services.AddAuthentication()
            .AddBearerToken(IdentityConstants.BearerScheme);

        services.AddIdentity<User, IdentityRole>()
            .AddEntityFrameworkStores<UserContext>()
            .AddApiEndpoints()
            .AddDefaultTokenProviders();

        services.AddTransient<IInitializer, RoleInitializer>();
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
