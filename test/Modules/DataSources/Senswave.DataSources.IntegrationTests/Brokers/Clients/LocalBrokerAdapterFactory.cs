using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MQTTnet.Adapter;
using Senswave.DataSources.BrokerConnection.Addresses;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Clients.Options;

namespace Senswave.DataSources.IntegrationTests.Brokers.Clients;

public static class LocalBrokerAdapterFactory
{
    public static IMqttClientAdapterFactory Create() => Create(new ClientOptions());

    public static IMqttClientAdapterFactory Create(ClientOptions clientOptions)
    {
        var options = Options.Create(new BrokerOptions { AllowPrivateAddresses = true, Client = clientOptions });
        var resolver = new BrokerAddressResolver(options, NullLogger<BrokerAddressResolver>.Instance);

        return new VerifiedMqttClientAdapterFactory(resolver, options);
    }
}
