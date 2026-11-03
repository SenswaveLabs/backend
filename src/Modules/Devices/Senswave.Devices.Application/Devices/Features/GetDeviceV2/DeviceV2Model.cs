namespace Senswave.Devices.Application.Devices.Features.GetDeviceV2;

public sealed class DeviceRoomV2Model
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class DeviceHomeV2Model
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public bool IsOwner { get; init; }
    public bool CanManage { get; init; }
}

public sealed class DeviceV2Model
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DeviceRoomV2Model? Room { get; init; }
    public DeviceHomeV2Model Home { get; init; } = new();
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
    public bool CanAct { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}
