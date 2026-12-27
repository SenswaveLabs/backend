using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MQTTnet.Adapter;
using Senswave.DataSources.BrokerConnection.Addresses;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.IntegrationTests.Brokers.Clients;

public static class LocalBrokerAdapterFactory
{
    public static IMqttClientAdapterFactory Create() => new VerifiedMqttClientAdapterFactory(
        new BrokerAddressResolver(
            Options.Create(new BrokerOptions { AllowPrivateAddresses = true }),
            NullLogger<BrokerAddressResolver>.Instance));
}
