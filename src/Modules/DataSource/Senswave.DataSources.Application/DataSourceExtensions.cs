using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Senswave.DataSources.Application;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DataSourceExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
