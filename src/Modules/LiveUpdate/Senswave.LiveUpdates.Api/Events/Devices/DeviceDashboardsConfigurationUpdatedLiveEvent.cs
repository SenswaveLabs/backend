namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>deviceDashboardsConfigurationUpdate</c>.</summary>
public sealed record DeviceDashboardsConfigurationUpdatedLiveEvent(Guid EventId, Guid DeviceId, Guid? DashboardId, string Change, DateTime OccurredAtUtc)
{
    public DeviceDashboardsConfigurationUpdatedLiveEvent(Guid deviceId, Guid? dashboardId) : this(Guid.Empty, deviceId, dashboardId, string.Empty, default) { }
}
