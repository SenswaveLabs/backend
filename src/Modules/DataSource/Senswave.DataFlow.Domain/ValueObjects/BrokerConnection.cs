using Senswave.Abstractions.ValueObjects;

namespace Senswave.DataSource.Domain.ValueObjects;

public class BrokerConnection : ValueObject
{
    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public short Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
}
