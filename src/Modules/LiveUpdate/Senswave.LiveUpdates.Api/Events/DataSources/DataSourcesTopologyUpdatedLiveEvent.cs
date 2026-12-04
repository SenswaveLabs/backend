namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>Sent as <c>dataSourcesTopologyUpdate</c>.</summary>
public sealed record DataSourcesTopologyUpdatedLiveEvent(Guid EventId, Guid DataSourceId, string Change, DateTime OccurredAtUtc);
