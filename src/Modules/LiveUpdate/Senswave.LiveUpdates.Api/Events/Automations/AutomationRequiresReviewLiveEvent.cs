namespace Senswave.LiveUpdates.Api.Events.Automations;

/// <summary>Sent as <c>automationRequiresReview</c> to the home owner.</summary>
public sealed record AutomationRequiresReviewLiveEvent(
    Guid EventId,
    Guid HomeId,
    Guid AutomationId,
    string ReviewType,
    DateTime OccurredAtUtc);
