namespace Senswave.Devices.Api.Devices.GetDevices;

public sealed class DeviceListRoomDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}

public sealed class DeviceListHomeDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
}

public sealed class DeviceListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
    public ManagementPermissionsDto Permissions { get; init; } = new();
    public DeviceListRoomDto? Room { get; init; }
    public DeviceListHomeDto Home { get; init; } = new();
}

public sealed class GetDevicesResponse
{
    public IReadOnlyCollection<DeviceListItemDto> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public ListPermissionsDto Permissions { get; init; } = new();
}
