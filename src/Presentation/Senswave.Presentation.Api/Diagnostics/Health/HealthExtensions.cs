namespace Senswave.Api.Diagnostics.Health;

public static class HealthExtensions
{
    public static IServiceCollection AddHealth(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<HealthOptions>(configuration.GetSection(HealthOptions.SectionName));

        return services;
    }
}
