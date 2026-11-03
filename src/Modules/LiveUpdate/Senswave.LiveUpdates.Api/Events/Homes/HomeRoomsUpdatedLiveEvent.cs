namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homeRoomsUpdate</c>.</summary>
public sealed record HomeRoomsUpdatedLiveEvent(Guid EventId, Guid HomeId, Guid RoomId, string Change, DateTime OccurredAtUtc);
