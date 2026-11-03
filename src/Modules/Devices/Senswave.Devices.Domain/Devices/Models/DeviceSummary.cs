namespace Senswave.Devices.Domain.Devices.Models;

public sealed class DeviceSummary
{
    public Guid Id { get; init; }
    public Guid HomeId { get; init; }
    public Guid HomeOwnerId { get; init; }
    public Guid? RoomId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}
