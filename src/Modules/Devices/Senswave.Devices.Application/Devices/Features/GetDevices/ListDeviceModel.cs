using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public record ListDeviceModel
{
    public Device Device { get; set; }

    public DeviceTile Tile { get; set; }

    public Operation? Operation { get; set; }

    public OperationValue? OperationValue { get; set; }

    public bool FaildToCalculateOperation { get; set; } = false;
}
