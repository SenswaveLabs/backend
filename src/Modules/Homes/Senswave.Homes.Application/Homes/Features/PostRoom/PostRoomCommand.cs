using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Features.PostRoom;

public class PostRoomCommand : ICommand<Room>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
}
