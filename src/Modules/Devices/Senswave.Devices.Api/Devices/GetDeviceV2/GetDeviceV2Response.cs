namespace Senswave.Devices.Api.Devices.GetDeviceV2;

public sealed class DeviceRoomV2Dto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class DeviceHomeV2Dto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public bool IsOwner { get; init; }
    public bool CanManage { get; init; }
}

public sealed class DeviceV2Response
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DeviceRoomV2Dto? Room { get; init; }
    public DeviceHomeV2Dto Home { get; init; } = new();
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
    public bool CanAct { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}
