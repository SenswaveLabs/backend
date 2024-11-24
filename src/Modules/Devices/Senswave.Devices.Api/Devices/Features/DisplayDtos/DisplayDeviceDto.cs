using Senswave.Devices.Domain.Devices.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Devices.Features.DisplayDtos;

public class DisplayDeviceDto
{
    public Guid Id { get; set; }
    public Guid? RoomId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string Type { get; set; }

    public JsonObject Display { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
