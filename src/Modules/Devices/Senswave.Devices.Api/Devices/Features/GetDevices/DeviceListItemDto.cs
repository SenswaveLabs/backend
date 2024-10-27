namespace Senswave.Devices.Api.Devices.Features.GetDevices;

public class DeviceListItemDto
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public Guid? RoomId { get; set; }
}
