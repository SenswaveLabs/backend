using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.ValueObjects;

public class DeviceStateOperation
{
    public Device Device { get; set; }

    public Guid DataReferenceId { get; set; }

    public string OnPayload { get; set; } = string.Empty;
    public bool HasOffPayload { get; set; }
    public string OffPayload { get; set; } = string.Empty;
}
