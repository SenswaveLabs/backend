using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.Domain;

public static class DataSourcesExtensions
{
    public static IServiceCollection AddDataSourcesDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BrokerOptions>(configuration.GetSection(BrokerOptions.SectionName));

        return services;
    }
}
