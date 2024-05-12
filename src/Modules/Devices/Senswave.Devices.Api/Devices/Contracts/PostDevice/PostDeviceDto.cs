namespace Senswave.Devices.Api.Devices.Contracts.PostDevice;

public class PostDeviceDto
{
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid? RoomId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;
}