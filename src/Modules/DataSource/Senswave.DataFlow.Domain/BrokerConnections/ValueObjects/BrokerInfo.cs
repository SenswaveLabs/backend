using Senswave.Abstractions.ValueObjects;

namespace Senswave.DataSources.Domain.BrokerConnections.ValueObjects;

public class BrokerInfo : ValueObject
{
    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Protocol { get; set; } = string.Empty;
    public short Port { get; set; }
}
