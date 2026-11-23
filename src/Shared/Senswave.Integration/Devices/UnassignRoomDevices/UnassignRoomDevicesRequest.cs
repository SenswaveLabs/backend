namespace Senswave.Integration.Devices.UnassignRoomDevices;

public record UnassignRoomDevicesRequest
{
    public Guid HomeId { get; init; }
    public Guid RoomId { get; init; }
}
