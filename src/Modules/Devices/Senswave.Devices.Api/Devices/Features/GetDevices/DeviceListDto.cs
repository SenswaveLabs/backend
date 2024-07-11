namespace Senswave.Devices.Api.Devices.Contracts.GetDevices;

public record DeviceListDto
{
    public IEnumerable<ListItemDeviceDto> Items { get; set; } = [];
}
