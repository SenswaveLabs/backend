namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>Sent as <c>dataSourceMetadataUpdate</c>.</summary>
public sealed record DataSourceMetadataUpdatedLiveEvent(Guid EventId, Guid DataSourceId, DateTime OccurredAtUtc);
