using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Senswave.DataSources.Application;

public static class DataSourcesExtensions
{
    public static IServiceCollection AddDataSourcesApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DataSourcesExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
