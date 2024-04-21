using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Infrastructure.Brokers.Repositories;

namespace Senswave.DataSources.Infrastructure;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IBrokerRepository, BrokerRepository>();
        services.AddScoped<ISubscribtionRepository, SubscribtionRepository>();

        return services;
    }
}
