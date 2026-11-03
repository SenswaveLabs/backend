namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homeSharingInvitationsUpdate</c>.</summary>
public sealed record HomeSharingInvitationsUpdatedLiveEvent(Guid EventId, Guid HomeId, Guid InvitationId, string Change, DateTime OccurredAtUtc);
