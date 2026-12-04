using Senswave.LiveUpdates.Api.Events.DataSources;

namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>
/// Version 1 of the additive Devices SignalR invalidation contract.
/// Events only tell a client which REST resource to refresh; REST remains the
/// source of truth. Keep names and required payload fields backwards compatible.
/// </summary>
public static class DevicesLiveEventNames
{
    /// <summary>
    /// Used for both device-list and Home Data Source topology changes. Clients
    /// refresh their REST topology after receiving this invalidation.
    /// </summary>
    public const string DevicesTopologyUpdate = "devicesTopologyUpdate";
    public const string HomeAccessRevoked = "homeAccessRevoked";
    public const string DeviceMetadataUpdate = "deviceMetadataUpdate";
    public const string DeviceOperationsConfigurationUpdate = "deviceOperationsConfigurationUpdate";
    public const string DeviceWidgetsConfigurationUpdate = "deviceWidgetsConfigurationUpdate";
    public const string DeviceDashboardsConfigurationUpdate = "deviceDashboardsConfigurationUpdate";
    public const string DevicePermissionsUpdate = "devicePermissionsUpdate";
    public const string WidgetsActionUpdate = "widgetsActionUpdate";
    public const string DataSourceStateUpdate = DataSourcesLiveEventNames.DataSourceStateUpdate;
}
