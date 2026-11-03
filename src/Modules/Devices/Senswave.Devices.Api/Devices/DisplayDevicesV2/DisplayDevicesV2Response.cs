using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Devices.DisplayDevicesV2;

public class DisplayDeviceTileV2Dto
{
    public string Type { get; set; } = string.Empty;
    public JsonNode? Value { get; set; }
    public JsonObject? Configuration { get; set; }
}

public class DisplayDevicePresenceV2Dto
{
    public string Type { get; set; } = string.Empty;
    public bool? Value { get; set; }
    public DateTime? LastSeenAtUtc { get; set; }
}

public class DisplayDeviceV2Dto
{
    public Guid Id { get; set; }
    public Guid HomeId { get; set; }
    public string HomeName { get; set; } = string.Empty;
    public Guid? RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public DisplayDeviceTileV2Dto Tile { get; set; } = new();
    public DisplayDevicePresenceV2Dto Presence { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public bool CanAct { get; set; }
    public bool CanManage { get; set; }
    public bool IsOwner { get; set; }
}

public class DisplayDevicesV2Response
{
    public List<DisplayDeviceV2Dto> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool CanCreate { get; set; }
}
