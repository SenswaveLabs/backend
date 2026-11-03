namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homeMetadataUpdate</c>.</summary>
public sealed record HomeMetadataUpdatedLiveEvent(Guid EventId, Guid HomeId, DateTime OccurredAtUtc);
