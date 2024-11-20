using Senswave.Abstractions.Commands;

namespace Senswave.Devices.Application.Devices.Features.TileAction;

public class DeviceTileActionCommand : ICommand
{
    public Guid DeviceId { get; set; }
    public Guid UserId { get; set; }
    public string Value { get; set; } = string.Empty;
}
