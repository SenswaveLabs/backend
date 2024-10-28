namespace Senswave.Homes.Application.Rooms.Features.PostRoom;

internal class PostRoomError
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home not found for user.");

    public static Error RoomAlreadyExists => Error.Conflict("RoomAlreadyUsed", "Room already exists in home");
}
