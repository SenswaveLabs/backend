using Senswave.Devices.Domain.Devices.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Devices.Models;

public class DisplayDeviceModel
{
    public Guid Id { get; set; }
    public Guid? RoomId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public DeviceTileType Type { get; set; } 

    public JsonObject Display { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
