namespace Senswave.Devices.Api.Devices.Features.GetDevices;

public class DeviceListItemDto
{
    public Guid Id { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public DeviceTileListDto Tile { get; set; } = new DeviceTileListDto();

    public Guid? RoomId { get; set; }
}
