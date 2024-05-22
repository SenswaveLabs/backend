using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Devices.Features.PatchDevice;

public class PatchDeviceCommand: ICommand
{
    public Guid OwnerId { get; set; } = Guid.Empty;
    public Guid DeviceId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
}