namespace Senswave.LiveUpdates.Api.Events.Devices;

/// <summary>Sent as <c>deviceWidgetsConfigurationUpdate</c>.</summary>
public sealed record DeviceWidgetsConfigurationUpdatedLiveEvent(Guid EventId, Guid DeviceId, Guid? WidgetId, string Change, DateTime OccurredAtUtc)
{
    public DeviceWidgetsConfigurationUpdatedLiveEvent(Guid deviceId, Guid? widgetId) : this(Guid.Empty, deviceId, widgetId, string.Empty, default) { }
}
