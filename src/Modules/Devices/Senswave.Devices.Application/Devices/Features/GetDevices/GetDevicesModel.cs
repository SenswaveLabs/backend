namespace Senswave.Devices.Application.Devices.Features.GetDevices;

public sealed class DeviceListRoomModel
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class DeviceListHomeModel
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
}

public sealed class DeviceListItemModel
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
    public DeviceListRoomModel? Room { get; init; }
    public DeviceListHomeModel Home { get; init; } = new();
}

public sealed class GetDevicesModel
{
    public IReadOnlyCollection<DeviceListItemModel> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanCreate { get; init; }
}
