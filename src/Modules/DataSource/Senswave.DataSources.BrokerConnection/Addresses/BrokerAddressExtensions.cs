using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MQTTnet.Adapter;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public static class BrokerAddressExtensions
{
    public static IServiceCollection AddVerifiedBrokerAddresses(this IServiceCollection services)
    {
        services.TryAddSingleton<IBrokerAddressResolver, BrokerAddressResolver>();
        services.TryAddSingleton<IMqttClientAdapterFactory, VerifiedMqttClientAdapterFactory>();

        return services;
    }
}
