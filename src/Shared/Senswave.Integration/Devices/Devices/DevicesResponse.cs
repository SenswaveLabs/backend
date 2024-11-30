using Senswave.Integration.Shared;

namespace Senswave.Integration.Devices.HomeAccessDevices;

public record DevicesResponse : BaseInternalResponse
{
    public List<Guid> Devices { get; set; } = [];
}
