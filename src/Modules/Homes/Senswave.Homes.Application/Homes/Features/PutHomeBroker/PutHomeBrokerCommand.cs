using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Homes.Features.PutHomeBroker;

public class PutHomeBrokerCommand : ICommand
{
    public Guid UserId { get; set; }
    public Guid HomeId { get; set; }
    public Guid BrokerId { get; set; }
}
