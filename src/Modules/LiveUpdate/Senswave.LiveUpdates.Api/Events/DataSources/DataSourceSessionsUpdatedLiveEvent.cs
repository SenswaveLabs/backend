namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>Sent as <c>dataSourceSessionsUpdate</c>.</summary>
public sealed record DataSourceSessionsUpdatedLiveEvent(Guid EventId, Guid DataSourceId, Guid SessionId, string Change, DateTime OccurredAtUtc);
