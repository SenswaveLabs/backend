using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Options;

namespace Senswave.Homes.Domain;

public static class HomesExtensions
{
    public static IServiceCollection AddHomesDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<HomeOptions>(configuration.GetSection(HomeOptions.SectionName));

        return services;
    }
}
