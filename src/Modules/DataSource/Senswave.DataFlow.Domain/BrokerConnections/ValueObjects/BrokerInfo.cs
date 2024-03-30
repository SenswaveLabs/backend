using Senswave.Abstractions.ValueObjects;

namespace Senswave.DataSource.Domain.Connections.ValueObjects;

public class BrokerInfo : ValueObject
{
    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public short Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
}
