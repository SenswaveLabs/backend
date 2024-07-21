using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Extensions;

public static class BrokerProtocolVersionExtensions
{
    public static bool IsValidForNetClient(this BrokerProtocolVersion version) => version switch
    {
        BrokerProtocolVersion.MqttV310 |
        BrokerProtocolVersion.MqttV311 |
        BrokerProtocolVersion.MqttV5 => true,
        _ => false,
    };
}
