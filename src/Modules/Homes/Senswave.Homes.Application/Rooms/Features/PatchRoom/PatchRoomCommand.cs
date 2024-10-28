using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Rooms.Features.PatchRoom;

public class PatchRoomCommand : ICommand
{
    public string Name { get; set; } = string.Empty;
    public Guid RoomId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
}
