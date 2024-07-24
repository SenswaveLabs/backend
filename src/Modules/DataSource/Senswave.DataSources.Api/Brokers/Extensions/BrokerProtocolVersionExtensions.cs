using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.Api.Brokers.Extensions;

public static class BrokerProtocolVersionExtensions
{
    //TODO: REMOE THIS FUNCTIONS FOR Domain
    public static BrokerProtocolVersion ToBrokerProtocolVersion(this string protocol) => protocol switch
    {
        "MqttV5" => BrokerProtocolVersion.MqttV5,
        "MqttV310" => BrokerProtocolVersion.MqttV310,
        "MqttV311" => BrokerProtocolVersion.MqttV311,
        "" => BrokerProtocolVersion.Empty,
        _ => BrokerProtocolVersion.Invalid
    };

    public static string FromBrokerProtocolVersion(this BrokerProtocolVersion protocol) => protocol switch
    {
        BrokerProtocolVersion.MqttV5 => "MqttV5",
        BrokerProtocolVersion.MqttV310 => "MqttV310",
        BrokerProtocolVersion.MqttV311 => "MqttV311",
        _ => "",
    };
}
