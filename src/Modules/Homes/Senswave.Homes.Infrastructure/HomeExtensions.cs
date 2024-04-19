using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Infrastructure.Homes.Repositories;

namespace Senswave.Homes.Infrastructure;

public static class HomeExtensions
{
    public static IServiceCollection AddDataSourcesInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IHomeRepository, HomesRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();

        return services;
    }
}