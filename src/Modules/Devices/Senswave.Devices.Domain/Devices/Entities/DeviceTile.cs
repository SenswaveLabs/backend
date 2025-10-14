using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Domain.Devices.Entities;

public class DeviceTile : AuditableEntity
{
    public Guid DeviceId { get; set; }

    public Device? Device { get; set; }

    public DeviceTileType Type { get; set; } = DeviceTileType.Default;

    public Guid? OperationId { get; set; } = null;

    public Operation? Operation { get; set; } = null;
}
