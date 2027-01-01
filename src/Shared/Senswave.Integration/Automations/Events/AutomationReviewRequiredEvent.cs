namespace Senswave.Integration.Automations.Events;

public record AutomationReviewRequiredEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid HomeId { get; init; }
    public Guid AutomationId { get; init; }
    public required DateTime OccurredAtUtc { get; init; }
}
