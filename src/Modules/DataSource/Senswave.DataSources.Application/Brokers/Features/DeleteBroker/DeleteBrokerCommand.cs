using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Features.DeleteBroker;

public class DeleteBrokerCommand : ICommand
{
    public Guid Id { get; set; } = Guid.Empty;
    public string UserId { get; set; } = string.Empty;
}