using Senswave.Abstractions.Commands;
using Senswave.DataSources.Domain.BrokerConnections.Entities;

namespace Senswave.DataSources.Domain.BrokerConnections.Commands;

public class CreateBrokerConnectionCommand : ICommand<BrokerConnection>
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public short Port { get; set; }
    public string Protocol { get; set; } = string.Empty;
}
