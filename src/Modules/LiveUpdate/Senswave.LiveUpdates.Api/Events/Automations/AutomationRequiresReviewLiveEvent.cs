namespace Senswave.LiveUpdates.Api.Events.Automations;

public sealed record AutomationRequiresReviewLiveEvent(Guid EventId, Guid HomeId, Guid AutomationId, DateTime OccurredAtUtc);
