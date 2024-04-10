using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Domain.BrokerConnections.Commands;

// If the bool variable is correct here (true -> deleted, false -> otherwise)
public class DeleteBrokerConnectionCommand: ICommand
{
    public Guid Id { get; set; } = Guid.Empty;
    public string UserId { get; set; } = String.Empty;
}