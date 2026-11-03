namespace Senswave.Integration.Devices.Events;

/// <summary>
/// Published after a device has been persisted. It keeps existing SignalR
/// subscriptions in sync without requiring a client reconnect.
/// </summary>
public record DeviceTopologyChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid HomeId { get; init; }
    public Guid DeviceId { get; init; }
    public bool IsDeleted { get; init; }
    public DeviceChangeKind Change => IsDeleted ? DeviceChangeKind.Deleted : DeviceChangeKind.Created;
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
