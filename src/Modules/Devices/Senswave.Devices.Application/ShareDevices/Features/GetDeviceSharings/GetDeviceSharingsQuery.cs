namespace Senswave.Devices.Application.ShareDevices.Features.GetDeviceSharings;

public class GetDeviceSharingsQuery : IQuery<List<DeviceSharingDto>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid DeviceId { get; set; } = Guid.Empty;
}