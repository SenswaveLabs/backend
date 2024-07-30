using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Brokers.Features.StopClient;

public class StopClientCommand : ICommand
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
