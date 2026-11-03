namespace Senswave.Integration.Homes.Events;

/// <summary>
/// Published after the data source assigned to a home changes.
/// </summary>
public record HomeDataSourceTopologyChangedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid HomeId { get; init; }
    public Guid? PreviousDataSourceId { get; init; }
    public Guid? CurrentDataSourceId { get; init; }
    public HomeChangeKind Change { get; init; }
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
