using Microsoft.Extensions.DependencyInjection;

namespace Senswave.DataSources.Domain;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesDomain(this IServiceCollection services)
    {
        return services;
    }
}
