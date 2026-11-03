namespace Senswave.Homes.Application.Rooms.Features.UpdateRoom;

internal class UpdateRoomErrors
{
    public static Error RoomNotFound => Error.NotFound("RoomNotFound", "Room not found.");
    public static Error RoomAlreadyExists => Error.Conflict("RoomAlreadyUsed", "Room already exists in home");
}
