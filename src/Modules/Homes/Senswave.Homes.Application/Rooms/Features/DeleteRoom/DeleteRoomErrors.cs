namespace Senswave.Homes.Application.Rooms.Features.DeleteRoom;

internal sealed class DeleteRoomErrors
{
    public static readonly Error RoomNotFound = Error.NotFound("RoomNotFound", "The specified room does not exist in the home.");
    public static readonly Error UnassignDevicesFailed = Error.ServerError("UnassignDevicesFailed", "Failed to unassign devices from room.");
}
