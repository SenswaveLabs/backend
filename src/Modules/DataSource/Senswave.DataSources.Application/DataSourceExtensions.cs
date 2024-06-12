using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using Senswave.DataSources.Application.Connection.Factories;
using Senswave.DataSources.Application.Connection.Features.ConnectionClearing;
using Senswave.DataSources.Application.Connection.Services;
using Senswave.DataSources.Domain.Connection.Services;

namespace Senswave.DataSources.Application;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(DataSourceExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton<IConnectionClientService, ConnectionServicesManager>();
        services.AddSingleton<MqttFactory>(); 
        services.AddSingleton<ConnectionClientFactory>();

        services.AddHostedService<ConnectionCleanupHostedService>();

        services.Configure<ConnectionCleanupConfiguration>(
            configuration
            .GetSection(ConnectionCleanupConfiguration.SectionName));

        return services;
    }
}
