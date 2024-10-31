using Senswave.Devices.Application.Devices.Features.GetDeviceSharings;
using Senswave.Devices.Domain.Devices.Entities.Sharing;

namespace Senswave.Devices.Application.Devices.Features.PostDeviceSharings;

public class DeviceSharingItemCommand
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public DeviceSharingType? SharingType { get; set; } = null;
}