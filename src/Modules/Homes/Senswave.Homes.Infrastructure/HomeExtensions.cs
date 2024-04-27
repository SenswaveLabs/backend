using Microsoft.Extensions.DependencyInjection;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Infrastructure.Homes.Repositories;

namespace Senswave.Homes.Infrastructure;

public static class HomeExtensions
{
    public static IServiceCollection AddHomesInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IHomeRepository, HomesRepository>();
        services.AddDbContext<HomeContext>();

        return services;
    }
}