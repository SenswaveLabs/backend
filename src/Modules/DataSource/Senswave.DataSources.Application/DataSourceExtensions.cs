using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using Senswave.DataSources.Application.Brokers.Factories;
using Senswave.DataSources.Application.Brokers.Services;
using Senswave.DataSources.Domain.Brokers.Services;

namespace Senswave.DataSources.Application;

public static class DataSourceExtensions
{
    public static IServiceCollection AddDataSourcesApplication(this IServiceCollection services)
    {
        var assembly = typeof(DataSourceExtensions).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton<IBrokerConnectionService, BrokerConnectionService>();
        services.AddSingleton<MqttFactory>(); 
        services.AddSingleton<BrokerConnectionFactory>();

        services.AddHostedService<BrokerConnectionInitializer>();

        return services;
    }
}
