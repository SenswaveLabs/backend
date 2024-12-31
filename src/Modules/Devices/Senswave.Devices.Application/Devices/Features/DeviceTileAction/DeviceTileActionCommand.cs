using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Application.Devices.Features.DeviceTileAction;

public class DeviceTileActionCommand : ICommand<DisplayDeviceModel>
{
    public Guid DeviceId { get; set; }
    public Guid UserId { get; set; }
    public string Value { get; set; } = string.Empty;
}
