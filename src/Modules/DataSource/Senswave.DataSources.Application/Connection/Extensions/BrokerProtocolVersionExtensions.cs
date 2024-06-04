using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Application.Connection.Extensions;

internal static class BrokerProtocolVersionExtensions
{
    internal static bool IsSupportedByManagedClient(this BrokerProtocolVersion version) => version switch
    {
        BrokerProtocolVersion.MqttV310 | 
        BrokerProtocolVersion.MqttV311 | 
        BrokerProtocolVersion.MqttV5 => true,
        _ => false,
    };
}
