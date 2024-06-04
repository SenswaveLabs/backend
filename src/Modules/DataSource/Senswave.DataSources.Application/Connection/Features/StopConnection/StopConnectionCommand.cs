using Senswave.Abstractions.Commands;

namespace Senswave.DataSources.Application.Connection.Features.StopConnection;

public class StopConnectionCommand : ICommand
{
    public Guid BrokerId { get; set; }
    public Guid UserId { get; set; }
}
