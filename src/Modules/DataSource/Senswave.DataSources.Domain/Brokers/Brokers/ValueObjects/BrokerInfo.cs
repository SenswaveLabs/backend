using Senswave.Abstractions.ValueObjects;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;

namespace Senswave.DataSources.Domain.Brokers.Brokers.ValueObjects;

public class BrokerInfo : ValueObject
{
    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public BrokerProtocolVersion ProtocolVersion { get; set; } = BrokerProtocolVersion.MqttV5;
    public int Port { get; set; }
    public bool UseTls { get; set; }
}
