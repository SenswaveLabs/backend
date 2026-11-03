namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homeSharingsUpdate</c>.</summary>
public sealed record HomeSharingsUpdatedLiveEvent(Guid EventId, Guid HomeId, Guid SharingId, string Change, DateTime OccurredAtUtc);
