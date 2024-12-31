using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Devices.Enums;

namespace Senswave.Devices.Application.Devices.Features.UpdateDevice;

public class UpdateDeviceCommand : ICommand
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;
    public DeviceTileType Type { get; set; } = DeviceTileType.Empty;
    public string Configuration { get; set; } = string.Empty;
}