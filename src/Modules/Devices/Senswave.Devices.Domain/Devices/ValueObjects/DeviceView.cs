using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.ValueObjects;

public class DeviceView
{
    public Device Device { get; set; }

    public string Icon { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
