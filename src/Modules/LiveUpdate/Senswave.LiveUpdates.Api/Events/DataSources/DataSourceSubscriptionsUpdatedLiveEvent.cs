namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>Sent as <c>dataSourceSubscriptionsUpdate</c>.</summary>
public sealed record DataSourceSubscriptionsUpdatedLiveEvent(Guid EventId, Guid DataSourceId, Guid? SubscriptionId, string Change, DateTime OccurredAtUtc);
