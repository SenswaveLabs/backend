using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Commands;

public class CreateBrokerConnectionCommand : ICommand<Domain.Brokers.Entities.Broker>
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
