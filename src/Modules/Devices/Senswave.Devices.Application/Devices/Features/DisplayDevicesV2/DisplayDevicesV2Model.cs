using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevicesV2;

public class DisplayDeviceItemV2Model
{
    public Guid Id { get; set; }
    public Guid HomeId { get; set; }
    public string HomeName { get; set; } = string.Empty;
    public Guid? RoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public DisplayDeviceTileModel Tile { get; set; } = new();
    public DisplayPresenceModel Presence { get; set; } = new();
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public bool CanAct { get; set; }
    public bool CanManage { get; set; }
    public bool IsOwner { get; set; }
}

public class DisplayDevicesV2Model
{
    public List<DisplayDeviceItemV2Model> Items { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool CanCreate { get; set; }
}
