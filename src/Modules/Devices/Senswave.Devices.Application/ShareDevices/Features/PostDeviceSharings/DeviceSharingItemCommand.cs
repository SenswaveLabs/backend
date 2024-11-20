using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;

public class DeviceSharingItemCommand
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public DeviceSharingType? SharingType { get; set; } = null;
}