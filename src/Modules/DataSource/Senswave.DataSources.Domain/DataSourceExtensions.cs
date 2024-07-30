using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.Domain.Brokers.Options;

namespace Senswave.DataSources.Domain;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesDomain(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<BrokerOptions>(BrokerOptions.SectionName);

        return services;
    }
}
