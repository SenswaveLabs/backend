namespace Senswave.Integration.DataSource.Events;

/// <summary>
/// Internal integration event used to invalidate a broker's paginated session list.
/// OwnerId is routing metadata and must not be exposed in the SignalR payload.
/// </summary>
public sealed record DataSourceSessionChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid DataSourceId { get; init; }
    public Guid OwnerId { get; init; }
    public Guid SessionId { get; init; }
    public DataSourceSessionChange Change { get; init; }
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
