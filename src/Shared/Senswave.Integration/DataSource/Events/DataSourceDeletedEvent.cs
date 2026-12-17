namespace Senswave.Integration.DataSource.Events;

/// <summary>
/// Published after a data source (broker) has been deleted with its subscriptions. Homes detach it,
/// and the broker connection stops a client that was started while the delete ran.
/// </summary>
public sealed record DataSourceDeletedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid BrokerId { get; init; } = Guid.Empty;
    public Guid OwnerId { get; init; } = Guid.Empty;
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
