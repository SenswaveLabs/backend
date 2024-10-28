using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Rooms.Entities;

namespace Senswave.Homes.Application.Rooms.Features.PostRoom;

public class PostRoomCommand : ICommand<Room>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
}
