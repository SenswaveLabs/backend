using MQTTnet.Formatter;
using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Application.Brokers.Extensions;

public static class BrokerProtocolVersionExtensions
{
    public static MqttProtocolVersion ToMqttProtocolVersion(this BrokerProtocolVersion brokerProtocolType) => brokerProtocolType switch
    {
        BrokerProtocolVersion.MqttV310 => MqttProtocolVersion.V310,
        BrokerProtocolVersion.MqttV311 => MqttProtocolVersion.V311,
        BrokerProtocolVersion.MqttV5 => MqttProtocolVersion.V500,
        _ => throw new InvalidCastException($"Couldnt cast BrokerProtocolVersion {brokerProtocolType} to MqttProtocolVersion.")
    };
}
