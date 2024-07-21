using Senswave.DataSources.Domain.Brokers.Enums;

namespace Senswave.DataSources.BrokerConnection.Models;

public class ClientData
{
    public Guid BrokerId { get; set; }
    public Guid SessionId { get; set; }

    public string Server { get; set; } = string.Empty;
    public int Port { get; set; }
    public string ClientName { get; set; } = string.Empty;

    public BrokerProtocolVersion ProtocolVersion { get; set; } //TODO: Possible Circullar dependency ? 
    public IList<string> Subscribtions { get; internal set; }
}
