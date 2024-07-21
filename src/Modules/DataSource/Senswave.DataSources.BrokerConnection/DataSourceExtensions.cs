using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.DataSources.BrokerConnection;

public static class DataSourceExtensions
{
    public static IServiceCollection AddBrokerConnection(this IServiceCollection services, IConfiguration configuration)
    {
        // TODO: Use Env to instert properly

        return services;
    }
}
