using Senswave.Devices.Domain.Devices.Entities.Sharing;

namespace Senswave.Devices.Application.Devices.Features.GetDeviceSharings;

public class GetDeviceSharingsQuery : IQuery<IList<DeviceSharingDto>>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid DeviceId { get; set; } = Guid.Empty;
}