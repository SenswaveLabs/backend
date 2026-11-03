namespace Senswave.Integration.Homes.Events;

/// <summary>
/// Internal integration event used to invalidate Homes REST resources. TargetUserIds
/// is routing metadata and must never be included in the SignalR payload.
/// </summary>
public sealed record HomeChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid HomeId { get; init; }
    public HomeChangeResource Resource { get; init; }
    public HomeChangeKind Change { get; init; }
    public Guid? ResourceId { get; init; }
    public IReadOnlyCollection<Guid> TargetUserIds { get; init; } = [];
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
