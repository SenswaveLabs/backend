namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homesTopologyUpdate</c>.</summary>
public sealed record HomesTopologyUpdatedLiveEvent(Guid EventId, Guid HomeId, string Change, DateTime OccurredAtUtc);
