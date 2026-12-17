namespace Senswave.Integration.Devices.Events;

/// <summary>
/// Published after operations have been deleted. It carries the names, because they cannot be read after the delete.
/// </summary>
public sealed record OperationsDeletedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid HomeId { get; init; }
    public IReadOnlyList<DeletedOperation> Operations { get; init; } = [];
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
