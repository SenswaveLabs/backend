namespace Senswave.Devices.Domain.Devices.Models;

public class DisplayDeviceModel
{
    public Guid Id { get; set; }
    public Guid? RoomId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public DisplayDeviceTileModel Tile { get; set; } = new();

    public DisplayPresenceModel Presence { get; set; } = new();

    /// <summary>
    /// Why the device could not be read. The tile is Invalid then.
    /// </summary>
    public Error? Error { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
