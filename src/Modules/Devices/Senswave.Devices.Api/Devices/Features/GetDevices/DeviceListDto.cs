using Senswave.Devices.Api.Devices.Features.CommonDto;

namespace Senswave.Devices.Api.Devices.Contracts.GetDevices;

public record DeviceListDto
{
    public IEnumerable<DeviceDto> Items { get; set; } = [];
}
