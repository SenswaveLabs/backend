namespace Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;

public class DeviceSharingsQuery : IQuery<List<DeviceSharingModel>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid DeviceId { get; set; } = Guid.Empty;
}