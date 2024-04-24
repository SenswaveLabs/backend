using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public class GetDevicesQuery : IQuery<IList<Device>>
{
    public Guid UserId { get; set; }
    public Guid HomeId { get; set; }
    public int Page { get; set; }
    public int Size { get; set; }
}
