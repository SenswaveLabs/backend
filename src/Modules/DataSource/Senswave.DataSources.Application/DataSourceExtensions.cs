using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Senswave.DataSources.Application;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesApplication(this IServiceCollection services)
    {
        var assembly = typeof(DataSourceExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
