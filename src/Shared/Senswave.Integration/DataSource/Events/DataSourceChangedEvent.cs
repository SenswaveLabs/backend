namespace Senswave.Integration.DataSource.Events;

/// <summary>
/// Internal integration event used to invalidate Data Source REST resources.
/// OwnerId is routing metadata and must not be exposed in the SignalR payload.
/// </summary>
public sealed record DataSourceChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid DataSourceId { get; init; }
    public Guid OwnerId { get; init; }
    public DataSourceChangeResource Resource { get; init; }
    public DataSourceChangeKind Change { get; init; }
    public Guid? SubscriptionId { get; init; }
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
