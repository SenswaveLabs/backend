using Senswave.Devices.Domain.Devices.Entities;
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
    public AccessLevel Access { get; init; }
}

public sealed class DeviceV2Model
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DeviceRoomV2Model? Room { get; init; }
    public DeviceHomeV2Model Home { get; init; } = new();

    public DeviceTile Tile { get; init; } = new();

    public DevicePresence Presence { get; init; } = new();
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
    public AccessLevel Access { get; init; }
}
