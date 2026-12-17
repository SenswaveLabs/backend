using Senswave.Devices.Domain.Operations.Models;

namespace Senswave.Devices.Domain.Devices.Models;

/// <summary>
/// What was deleted together with a device.
/// </summary>
public class DeletedDeviceModel
{
    public Guid DeviceId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public List<OperationIdentityModel> Operations { get; set; } = [];
}
