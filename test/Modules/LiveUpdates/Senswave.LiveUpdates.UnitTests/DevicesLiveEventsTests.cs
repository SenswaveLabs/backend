using System.Text.Json;
using Senswave.LiveUpdates.Api.Events;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api.Events.DataSources;

namespace Senswave.LiveUpdates.UnitTests;

[Trait("Collection", "UnitTests")]
public class DevicesLiveEventsTests
{
    [Fact]
    public void EventNames_AreStableAndPayloadsContainRequiredFields()
    {
        Assert.Equal("devicesTopologyUpdate", DevicesLiveEventNames.DevicesTopologyUpdate);
        Assert.Equal("homeAccessRevoked", DevicesLiveEventNames.HomeAccessRevoked);
        Assert.Equal("deviceMetadataUpdate", DevicesLiveEventNames.DeviceMetadataUpdate);
        Assert.Equal("deviceOperationsConfigurationUpdate", DevicesLiveEventNames.DeviceOperationsConfigurationUpdate);
        Assert.Equal("deviceWidgetsConfigurationUpdate", DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate);
        Assert.Equal("deviceDashboardsConfigurationUpdate", DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate);
        Assert.Equal("devicePermissionsUpdate", DevicesLiveEventNames.DevicePermissionsUpdate);
        Assert.Equal("widgetsActionUpdate", DevicesLiveEventNames.WidgetsActionUpdate);
        Assert.Equal("dataSourceStateUpdate", DevicesLiveEventNames.DataSourceStateUpdate);

        var eventId = Guid.NewGuid();
        var homeId = Guid.NewGuid();
        var deviceId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        AssertPayload(new DevicesTopologyUpdatedLiveEvent(eventId, homeId, deviceId, "Created", occurredAtUtc),
            "eventId", "homeId", "deviceId", "change", "occurredAtUtc");
        AssertPayload(new HomeAccessRevokedLiveEvent(Guid.NewGuid()), "homeId");
        AssertPayload(new DeviceMetadataUpdatedLiveEvent(eventId, deviceId, occurredAtUtc),
            "eventId", "deviceId", "occurredAtUtc");
        AssertPayload(new DeviceOperationsConfigurationUpdatedLiveEvent(eventId, deviceId, null, "Deleted", occurredAtUtc),
            "eventId", "deviceId", "operationId", "change", "occurredAtUtc");
        AssertPayload(new DeviceWidgetsConfigurationUpdatedLiveEvent(eventId, deviceId, null, "Updated", occurredAtUtc),
            "eventId", "deviceId", "widgetId", "change", "occurredAtUtc");
        AssertPayload(new DeviceDashboardsConfigurationUpdatedLiveEvent(eventId, deviceId, null, "Created", occurredAtUtc),
            "eventId", "deviceId", "dashboardId", "change", "occurredAtUtc");
        AssertPayload(new DevicePermissionsUpdatedLiveEvent(eventId, deviceId, occurredAtUtc),
            "eventId", "deviceId", "occurredAtUtc");

        var permissionsJson = JsonSerializer.Serialize(
            new DevicePermissionsUpdatedLiveEvent(eventId, deviceId, occurredAtUtc),
            LiveEventSerialization.Options);
        Assert.DoesNotContain("userId", permissionsJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("actorUserId", permissionsJson, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("group", permissionsJson, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DataSourceEventNames_AreStableAndPayloadsContainNoRoutingMetadata()
    {
        var eventId = Guid.NewGuid();
        var dataSourceId = Guid.NewGuid();
        var occurredAtUtc = DateTime.UtcNow;

        Assert.Equal("dataSourcesTopologyUpdate", DataSourcesLiveEventNames.DataSourcesTopologyUpdate);
        Assert.Equal("dataSourceMetadataUpdate", DataSourcesLiveEventNames.DataSourceMetadataUpdate);
        Assert.Equal("dataSourceSubscriptionsUpdate", DataSourcesLiveEventNames.DataSourceSubscriptionsUpdate);
        Assert.Equal("dataSourceStateUpdate", DataSourcesLiveEventNames.DataSourceStateUpdate);
        Assert.Equal("dataSourceSessionsUpdate", DataSourcesLiveEventNames.DataSourceSessionsUpdate);

        AssertPayload(
            new DataSourcesTopologyUpdatedLiveEvent(eventId, dataSourceId, "Created", occurredAtUtc),
            "eventId", "dataSourceId", "change", "occurredAtUtc");
        AssertPayload(
            new DataSourceMetadataUpdatedLiveEvent(eventId, dataSourceId, occurredAtUtc),
            "eventId", "dataSourceId", "occurredAtUtc");
        AssertPayload(
            new DataSourceSubscriptionsUpdatedLiveEvent(eventId, dataSourceId, null, "Reset", occurredAtUtc),
            "eventId", "dataSourceId", "subscriptionId", "change", "occurredAtUtc");
        AssertPayload(
            new DataSourceStateUpdatedLiveEvent(eventId, dataSourceId, "Working", occurredAtUtc),
            "eventId", "dataSourceId", "state", "occurredAtUtc");
        AssertPayload(
            new DataSourceSessionsUpdatedLiveEvent(eventId, dataSourceId, Guid.NewGuid(), "Finished", occurredAtUtc),
            "eventId", "dataSourceId", "sessionId", "change", "occurredAtUtc");

        var serialized = JsonSerializer.Serialize(
            new DataSourceMetadataUpdatedLiveEvent(eventId, dataSourceId, occurredAtUtc),
            LiveEventSerialization.Options);
        Assert.DoesNotContain("ownerId", serialized, StringComparison.OrdinalIgnoreCase);
    }

    private static void AssertPayload<T>(T payload, params string[] properties)
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(payload, LiveEventSerialization.Options));
        foreach (var property in properties)
            Assert.True(document.RootElement.TryGetProperty(property, out _), $"Missing '{property}'.");
    }
}
