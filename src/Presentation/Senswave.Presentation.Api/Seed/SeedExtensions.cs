using Senswave.Api.Seed.Configuration;
using Senswave.Api.Seed.Services;

namespace Senswave.Api.Seed;

public static class SeedExtensions
{
    public static IServiceCollection AddSeed(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SeedConfiguration>(configuration.GetSection(SeedConfiguration.SectionName));

        services.AddHostedService<UserSeedHostedService>();
        services.AddHostedService<AdminSeedHostedService>();

        return services;
    }
}
