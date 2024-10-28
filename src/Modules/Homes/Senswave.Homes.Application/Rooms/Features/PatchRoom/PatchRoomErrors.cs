namespace Senswave.Homes.Application.Rooms.Features.PatchRoom;

internal class PatchRoomErrors
{
    public static Error RoomNotFound => Error.NotFound("RoomNotFound", "Room not found.");
}
