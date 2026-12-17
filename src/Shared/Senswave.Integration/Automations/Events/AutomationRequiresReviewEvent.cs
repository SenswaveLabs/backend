namespace Senswave.Integration.Automations.Events;

/// <summary>
/// Published after an automation was disabled and needs the owner's review, for example because one of its operations was deleted.
/// </summary>
public sealed record AutomationRequiresReviewEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public Guid AutomationId { get; init; }
    public Guid HomeId { get; init; }
    public Guid OwnerId { get; init; }
    public string ReviewType { get; init; } = string.Empty;
    public DateTime OccurredAtUtc { get; init; } = DateTime.UtcNow;
}
