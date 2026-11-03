namespace Senswave.Devices.Application.Devices.Features.GetDeviceV2;

public class GetDeviceV2Query : IQuery<DeviceV2Model>
{
    public Guid UserId { get; set; }
    public Guid DeviceId { get; set; }
}
