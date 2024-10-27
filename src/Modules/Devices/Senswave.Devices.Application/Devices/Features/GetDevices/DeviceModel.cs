using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public record DeviceModel
{
    public Device Device { get; set; }

    public string Data { get; set; }

    public bool FaildToCalculateData { get; set; } = false;
}
