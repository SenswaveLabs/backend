namespace Senswave.Integration.Devices.Events;

/// <summary>
/// A lightweight invalidation signal. REST remains the source of truth for the
/// changed configuration and the event is intentionally safe to de-duplicate.
/// </summary>
public record DeviceConfigurationChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid DeviceId { get; init; }
    public Guid? OperationId { get; init; }
    public Guid? WidgetId { get; init; }
    public Guid? DashboardId { get; init; }
    public DeviceConfigurationChangeType ChangeType { get; init; }
    public DeviceChangeKind Change { get; init; }
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
