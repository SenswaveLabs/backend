using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Modules;
using Senswave.Abstractions.Persistence;
using Senswave.Users.Application;
using Senswave.Users.Application.Auth;
using Senswave.Users.Domain.Diagnostics;
using Senswave.Users.Domain.ValueObjects;
using Senswave.Users.Infrastructure;
using Senswave.Users.Infrastructure.Options;

namespace Senswave.Users.Api;

public class UsersModule : ISenswaveModule
{
    public const string ModuleName = "User";

    public const string DefaultListenerName = UsersActivityProvider.DefaultListenerName;

    public const string UserTag = $"{ModuleName} - Users";
    public const string AuthorizationTag = $"{ModuleName} - Authorization";
    public const string LegalTag = $"{ModuleName} - Legal";

    public static string GroupName => ModuleName.ToLowerInvariant();

    public string Name => ModuleName;

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(UsersModule).Assembly;

        services.AddMinimalApiEndpoints(assembly);

        services.Configure<IdentityOptions>(options =>
        {
            // Password settings.
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 10;
            options.Password.RequiredUniqueChars = 1;

            // Lockout settings.
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings.
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
            options.User.RequireUniqueEmail = true;

            // SignIn settings.
            options.SignIn.RequireConfirmedEmail = true;

            // The reset endpoint does not count wrong codes, so the code must be long. The email and phone
            // providers of Identity make 6-digit codes that can be guessed.
            options.Tokens.PasswordResetTokenProvider = PasswordResetTokenOptions.ProviderName;
        });

        services.Configure<DataProtectionTokenProviderOptions>(o =>
        {
            o.TokenLifespan = TimeSpan.FromDays(1);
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
            .AddBearerToken(IdentityConstants.BearerScheme, options =>
            {
                options.Events = new BearerTokenEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/signalr"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddOptions<BearerTokenOptions>(IdentityConstants.BearerScheme)
            .Configure<IOptions<AuthOptions>>((bearer, auth) =>
            {
                bearer.BearerTokenExpiration = TimeSpan.FromMinutes(auth.Value.AccessTokenExpirationMinutes);
                bearer.RefreshTokenExpiration = TimeSpan.FromDays(auth.Value.RefreshTokenExpirationDays);
            });

        services.AddTransient<IDatabaseInitializer, RoleInitializer>();

        services.AddUsersApplication(configuration)
            .AddUsersInfrastructure(configuration);
    }
}
