namespace Senswave.LiveUpdates.Api.Events.Homes;

/// <summary>Sent as <c>homeDataSourceUpdate</c>.</summary>
public sealed record HomeDataSourceUpdatedLiveEvent(Guid EventId, Guid HomeId, Guid? DataSourceId, string Change, DateTime OccurredAtUtc);
