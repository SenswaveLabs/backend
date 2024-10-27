namespace Senswave.Devices.Api.Devices.Features.GetDevices;

public record DeviceListDto
{
    public IEnumerable<DeviceListItemDto> Items { get; set; } = [];
}
