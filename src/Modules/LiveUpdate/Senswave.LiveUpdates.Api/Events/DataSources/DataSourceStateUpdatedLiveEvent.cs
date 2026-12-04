namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>Sent as <c>dataSourceStateUpdate</c>.</summary>
public sealed record DataSourceStateUpdatedLiveEvent(Guid EventId, Guid DataSourceId, string State, DateTime OccurredAtUtc);
