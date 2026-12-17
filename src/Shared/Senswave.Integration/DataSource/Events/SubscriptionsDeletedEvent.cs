namespace Senswave.Integration.DataSource.Events;

/// <summary>
/// Published after subscriptions have been deleted. Modules that refer to them clean up their references.
/// </summary>
public sealed record SubscriptionsDeletedEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public IReadOnlyList<Guid> SubscriptionIds { get; init; } = [];
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
