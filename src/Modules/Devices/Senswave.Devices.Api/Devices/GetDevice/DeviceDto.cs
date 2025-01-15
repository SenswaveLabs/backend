using Senswave.Devices.Api.Devices.DisplayDevice;

namespace Senswave.Devices.Api.Devices.GetDevice;

public record DeviceDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Icon { get; set; }
    public Guid? RoomId { get; set; }

    public DeviceTileDto Tile { get; set; } = new DeviceTileDto();
}
