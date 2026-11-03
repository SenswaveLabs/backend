using System.Diagnostics.Metrics;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Integration.Devices.Events;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.LiveUpdates.Api;
using Senswave.LiveUpdates.Api.Diagnostics;
using Senswave.LiveUpdates.Api.Extensions;
using Senswave.LiveUpdates.Api.Hubs;
using Senswave.LiveUpdates.Api.Services.DevicesUpdates;

namespace Senswave.LiveUpdates.UnitTests.Services;

public sealed class DevicesUpdateServiceTests : IDisposable
{
    private readonly Mock<IHubContext<LiveUpdatesHub, ILiveUpdatesHub>> hubContext = new();
    private readonly Mock<IHubClients<ILiveUpdatesHub>> clients = new();
    private readonly Mock<ILiveUpdatesHub> recipient = new();
    private readonly ServiceProvider services;
    private readonly List<MeterListener> listeners = [];
    private readonly DevicesUpdateService service;

    public DevicesUpdateServiceTests()
    {
        clients.Setup(value => value.Group(It.IsAny<string>())).Returns(recipient.Object);
        clients.Setup(value => value.Groups(It.IsAny<IReadOnlyList<string>>())).Returns(recipient.Object);
        clients.Setup(value => value.Clients(It.IsAny<IReadOnlyList<string>>())).Returns(recipient.Object);
        recipient.Setup(value => value.Update(It.IsAny<string>(), It.IsAny<JsonNode>())).Returns(Task.CompletedTask);
        hubContext.Setup(value => value.Clients).Returns(clients.Object);

        services = new ServiceCollection().AddMetrics().BuildServiceProvider();
        service = new DevicesUpdateService(
            Mock.Of<ILiveUpdatesActivityProvider>(),
            new LiveUpdatesMetrics(services.GetRequiredService<IMeterFactory>()),
            hubContext.Object,
            Mock.Of<ILogger<DevicesUpdateService>>());
    }

    [Theory]
    [InlineData(DeviceConfigurationChangeType.Metadata, "deviceMetadataUpdate", null)]
    [InlineData(DeviceConfigurationChangeType.Operations, "deviceOperationsConfigurationUpdate", "operationId")]
    [InlineData(DeviceConfigurationChangeType.Widgets, "deviceWidgetsConfigurationUpdate", "widgetId")]
    [InlineData(DeviceConfigurationChangeType.Dashboards, "deviceDashboardsConfigurationUpdate", "dashboardId")]
    public async Task UpdateConfiguration_MapsResourceAndPreservesEventIdentity(
        DeviceConfigurationChangeType resource,
        string expectedUpdateType,
        string? resourceProperty)
    {
        var update = new DeviceConfigurationChangedEvent
        {
            EventId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid(),
            OperationId = Guid.NewGuid(),
            WidgetId = Guid.NewGuid(),
            DashboardId = Guid.NewGuid(),
            ChangeType = resource,
            Change = DeviceChangeKind.Deleted,
            OccurredAtUtc = DateTime.UtcNow,
        };
        string? updateType = null;
        JsonNode? payload = null;
        recipient.Setup(value => value.Update(It.IsAny<string>(), It.IsAny<JsonNode>()))
            .Callback<string, JsonNode>((type, data) => { updateType = type; payload = data; })
            .Returns(Task.CompletedTask);

        await service.UpdateConfiguration(update, CancellationToken.None);

        Assert.Equal(expectedUpdateType, updateType);
        Assert.Equal(update.EventId, payload!["eventId"]!.GetValue<Guid>());
        Assert.Equal(update.DeviceId, payload["deviceId"]!.GetValue<Guid>());
        Assert.Equal(update.OccurredAtUtc, payload["occurredAtUtc"]!.GetValue<DateTime>());
        if (resourceProperty is not null)
        {
            Assert.Equal("Deleted", payload["change"]!.GetValue<string>());
            Assert.NotNull(payload[resourceProperty]);
        }
        clients.Verify(value => value.Group(update.DeviceId.ToDevicesGroupName()), Times.Once);
    }

    [Fact]
    public async Task UpdatePermissions_RoutesToDistinctPrivateUserGroupsWithoutRoutingMetadata()
    {
        var actorUserId = Guid.NewGuid();
        var affectedUserId = Guid.NewGuid();
        var update = new DevicePermissionsChangedEvent
        {
            EventId = Guid.NewGuid(),
            DeviceId = Guid.NewGuid(),
            ActorUserId = actorUserId,
            UserId = affectedUserId,
            OccurredAtUtc = DateTime.UtcNow,
        };
        JsonNode? payload = null;
        recipient.Setup(value => value.Update(DevicesLiveEventNames.DevicePermissionsUpdate, It.IsAny<JsonNode>()))
            .Callback<string, JsonNode>((_, data) => payload = data)
            .Returns(Task.CompletedTask);

        await service.UpdatePermissions(update, CancellationToken.None);

        clients.Verify(value => value.Groups(It.Is<IReadOnlyList<string>>(groups =>
            groups.Count == 2 &&
            groups.Contains(actorUserId.ToUsersGroupName()) &&
            groups.Contains(affectedUserId.ToUsersGroupName()))), Times.Once);
        Assert.Equal(update.EventId, payload!["eventId"]!.GetValue<Guid>());
        Assert.Null(payload["userId"]);
        Assert.Null(payload["actorUserId"]);
    }

    [Fact]
    public async Task UpdatePermissions_DeduplicatesSameUserAndRecordsSuccessMetric()
    {
        var measurements = ListenForDeviceMetrics();
        var userId = Guid.NewGuid();
        var update = new DevicePermissionsChangedEvent
        {
            DeviceId = Guid.NewGuid(),
            ActorUserId = userId,
            UserId = userId,
        };

        await service.UpdatePermissions(update, CancellationToken.None);

        clients.Verify(value => value.Groups(It.Is<IReadOnlyList<string>>(groups => groups.Count == 1)), Times.Once);
        Assert.Contains("senswave.live_updates.device.sent", measurements);
    }

    [Fact]
    public async Task UpdateConfiguration_WhenSignalRFails_RecordsFailureMetricAndRethrows()
    {
        var measurements = ListenForDeviceMetrics();
        recipient.Setup(value => value.Update(It.IsAny<string>(), It.IsAny<JsonNode>()))
            .ThrowsAsync(new InvalidOperationException("SignalR failure"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateConfiguration(new DeviceConfigurationChangedEvent
        {
            DeviceId = Guid.NewGuid(),
            ChangeType = DeviceConfigurationChangeType.Metadata,
            Change = DeviceChangeKind.Updated,
        }, CancellationToken.None));

        Assert.Contains("senswave.live_updates.device.failures", measurements);
    }

    private List<string> ListenForDeviceMetrics()
    {
        var measurements = new List<string>();
        var listener = new MeterListener
        {
            InstrumentPublished = (instrument, currentListener) =>
            {
                if (instrument.Meter.Name == LiveUpdatesModule.DefaultMeterName)
                    currentListener.EnableMeasurementEvents(instrument);
            },
        };
        listener.SetMeasurementEventCallback<long>((instrument, _, _, _) => measurements.Add(instrument.Name));
        listener.Start();
        listeners.Add(listener);
        return measurements;
    }

    public void Dispose()
    {
        foreach (var listener in listeners)
            listener.Dispose();
        services.Dispose();
    }
}
