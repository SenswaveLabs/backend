namespace Senswave.Integration.Devices.Events;

/// <summary>
/// Sent after a device sharing override changes. The recipient is deliberately
/// explicit so unrelated users do not refresh their effective permissions.
/// </summary>
public record DevicePermissionsChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid DeviceId { get; init; }
    public Guid ActorUserId { get; init; }
    public Guid UserId { get; init; }
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
