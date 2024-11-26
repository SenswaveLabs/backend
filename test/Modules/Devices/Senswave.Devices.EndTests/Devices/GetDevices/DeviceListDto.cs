namespace Senswave.Devices.EndTests.DevicesTests.GetDevices;

internal class DeviceListDto
{
    [JsonPropertyName("items")]
    public IEnumerable<DeviceListItemDto> Items { get; set; } = [];
}
