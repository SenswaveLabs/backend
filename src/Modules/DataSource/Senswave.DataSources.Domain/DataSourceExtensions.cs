using Microsoft.Extensions.DependencyInjection;

namespace Senswave.DataSources.Domain;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesDomain(this IServiceCollection services)
    {
        services.AddDbContext<DataSourceContext>();

        return services;
    }
}
