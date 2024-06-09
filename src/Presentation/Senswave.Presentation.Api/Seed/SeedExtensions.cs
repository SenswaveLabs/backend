using Senswave.Api.Seed.Configuration;
using Senswave.Api.Seed.Services;
using Senswave.Api.Seed.Services.Implementations;

namespace Senswave.Api.Seed;

public static class SeedExtensions
{
    public static IServiceCollection AddSeed(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SeedConfiguration>(configuration.GetSection(SeedConfiguration.SectionName));

        services.AddScoped<IDatabaseSeed, UserSeed>();
        services.AddScoped<IDatabaseSeed, AdminSeed>();

        return services;
    }
}
