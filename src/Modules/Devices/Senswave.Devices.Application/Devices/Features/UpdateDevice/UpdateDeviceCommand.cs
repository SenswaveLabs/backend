using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.Application.Devices.Features.UpdateDevice;

public class UpdateDeviceCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public Guid TileOperationId { get; set; } = Guid.Empty;
    public DeviceTileType TileType { get; set; } = DeviceTileType.Empty;

    public Guid PresenceOperationId { get; set; } = Guid.Empty;
    public DevicePresenceType PresenceType { get; set; } = DevicePresenceType.Empty;
}