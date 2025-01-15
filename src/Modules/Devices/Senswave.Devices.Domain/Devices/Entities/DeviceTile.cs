using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Devices.Domain.Devices.Entities;

public class DeviceTile : AuditableEntity
{
    public Guid DeviceId { get; set; }
    public Device Device { get; set; }

    public DeviceTileType Type { get; set; } = DeviceTileType.None;

    public Guid? OperationId { get; set; }
    public Operation? Operation { get; set; }

    [MaxLength(EntitiesConst.Configuration.MaxLenght)]
    public string Configuration { get; set; } = "{}";
}
