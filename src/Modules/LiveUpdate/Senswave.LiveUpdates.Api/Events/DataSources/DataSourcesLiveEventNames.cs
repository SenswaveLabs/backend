namespace Senswave.LiveUpdates.Api.Events.DataSources;

/// <summary>
/// Version 1 of the additive Data Sources SignalR invalidation contract.
/// REST remains the source of truth; payloads never contain broker credentials
/// or connection configuration.
/// </summary>
public static class DataSourcesLiveEventNames
{
    public const string DataSourcesTopologyUpdate = "dataSourcesTopologyUpdate";
    public const string DataSourceMetadataUpdate = "dataSourceMetadataUpdate";
    public const string DataSourceSubscriptionsUpdate = "dataSourceSubscriptionsUpdate";
    public const string DataSourceStateUpdate = "dataSourceStateUpdate";
    public const string DataSourceSessionsUpdate = "dataSourceSessionsUpdate";
}
