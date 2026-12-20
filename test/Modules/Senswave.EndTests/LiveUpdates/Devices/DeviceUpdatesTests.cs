using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataTransfer.Devices;
using Senswave.LiveUpdates.Api.Events.Devices;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.LiveUpdates.Devices;

[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class DeviceUpdatesTests(BaseTestEnvironment factory) : BaseSignalRFeatureTest(factory)
{
    public static List<object[]> ValidHomeSharingTypes => HomePriviliges;

    [Fact]
    public async Task UserReceivesDeviceTileUpdates()
    {
        // Arrange
        var receivedDeviceId = Guid.Empty;
        var (_, connection, brokerId, homeId, deviceId) = await InitializeSignalR();
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            receivedDeviceId = Guid.Parse(data["deviceId"]!.ToString());
        });

        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        var message = new DeviceTileActionEvent
        {
            DeviceId = deviceId
        };

        // Act
        await service.Publish(message);
        await Wait.Until(() => receivedDeviceId == deviceId, "tile update of the device");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.Equal(deviceId, receivedDeviceId);
    }

    [Theory]
    [MemberData(nameof(ValidHomeSharingTypes))]
    public async Task FriendReceivesDeviceTileUpdates(string sharingType)
    {
        // Arrange
        var receivedDeviceId = Guid.Empty;
        var (_, connection, brokerId, homeId, deviceId) = await InitializeSignalR();
        await PrepareHomeSharingForAdmin(homeId, sharingType);
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            receivedDeviceId = Guid.Parse(data["deviceId"]!.ToString());
        });

        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        var message = new DeviceTileActionEvent
        {
            DeviceId = deviceId
        };

        // Act
        await service.Publish(message);
        await Wait.Until(() => receivedDeviceId == deviceId, "tile update of the device");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.Equal(deviceId, receivedDeviceId);
    }

    [Fact]
    public async Task ActiveHomeConnectionReceivesCreateAndDeleteTopologyWithCurrentRestState()
    {
        var (client, connection, _, homeId, _) = await InitializeSignalR();
        var created = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        var deleted = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType != DevicesLiveEventNames.DevicesTopologyUpdate)
                return;
            if (data["change"]?.ToString() == "Created")
                created.TrySetResult(data);
            if (data["change"]?.ToString() == "Deleted")
                deleted.TrySetResult(data);
        });

        var deviceId = await PostDeviceWithName(homeId, $"Live {Guid.NewGuid():N}");
        var createdPayload = await created.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(homeId.ToString(), createdPayload["homeId"]?.ToString());
        Assert.Equal(deviceId.ToString(), createdPayload["deviceId"]?.ToString());
        Assert.NotNull(createdPayload["eventId"]);
        Assert.NotNull(createdPayload["occurredAtUtc"]);
        Assert.True((await client.GetAsync($"{Paths.DevicesPath}/{deviceId}")).IsSuccessStatusCode);

        var response = await client.DeleteAsync($"{Paths.DevicesPath}/{deviceId}");
        Assert.True(response.IsSuccessStatusCode);
        var deletedPayload = await deleted.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(deviceId.ToString(), deletedPayload["deviceId"]?.ToString());
        Assert.NotEqual(createdPayload["eventId"]?.ToString(), deletedPayload["eventId"]?.ToString());
    }

    [Fact]
    public async Task ConfigurationMutationsEmitTypedInvalidationsWithStablePayloads()
    {
        var (_, connection, _, _, deviceId) = await InitializeSignalR();
        var operationUpdate = AwaitUpdate(connection, DevicesLiveEventNames.DeviceOperationsConfigurationUpdate);
        var operationId = await PostBooleanOperation(deviceId);
        var operationPayload = await operationUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        AssertInvalidation(operationPayload, deviceId, "Created", "operationId", operationId);

        var widgetUpdate = AwaitUpdate(connection, DevicesLiveEventNames.DeviceWidgetsConfigurationUpdate);
        var widgetId = await PostButtonWidget(operationId);
        var widgetPayload = await widgetUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        AssertInvalidation(widgetPayload, deviceId, "Created", "widgetId", widgetId);

        var dashboardUpdate = AwaitUpdate(connection, DevicesLiveEventNames.DeviceDashboardsConfigurationUpdate);
        var dashboardId = await PostDashboard(deviceId);
        var dashboardPayload = await dashboardUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        AssertInvalidation(dashboardPayload, deviceId, "Created", "dashboardId", dashboardId);

        var metadataUpdate = AwaitUpdate(connection, DevicesLiveEventNames.DeviceMetadataUpdate);
        await PatchDeviceWithSwitchTile(deviceId, operationId);
        var metadataPayload = await metadataUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(deviceId.ToString(), metadataPayload["deviceId"]?.ToString());
        Assert.NotNull(metadataPayload["eventId"]);
        Assert.NotNull(metadataPayload["occurredAtUtc"]);
    }

    [Fact]
    public async Task PermissionsInvalidationReachesActorAndAffectedUserButNotUnrelatedUser()
    {
        var (_, ownerConnection, _, homeId, deviceId) = await InitializeSignalR();
        await PrepareHomeSharingForAdmin(homeId);

        var adminClient = CreateUnauthorizedClient();
        var adminConnection = await adminClient.ToSignalR(CreateHandler(), useAdmin: true);
        var intruderClient = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(intruderClient);
        var intruderToken = intruderClient.DefaultRequestHeaders.Authorization!.Parameter;
        var intruderConnection = new HubConnectionBuilder()
            .WithUrl(intruderClient.ToLiveUpdatesUrl(), options =>
            {
                options.HttpMessageHandlerFactory = _ => CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult(intruderToken);
            })
            .Build();

        var ownerUpdate = AwaitUpdate(ownerConnection, DevicesLiveEventNames.DevicePermissionsUpdate);
        var adminUpdate = AwaitUpdate(adminConnection, DevicesLiveEventNames.DevicePermissionsUpdate);
        var intruderReceived = false;
        intruderConnection.On<string, JsonObject>("Update", (type, _) =>
            intruderReceived |= type == DevicesLiveEventNames.DevicePermissionsUpdate);

        await adminConnection.StartAsync();
        await intruderConnection.StartAsync();
        await PrepareDeviceSharing("Display", deviceId);

        var ownerPayload = await ownerUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var adminPayload = await adminUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        Assert.Equal(ownerPayload["eventId"]?.ToString(), adminPayload["eventId"]?.ToString());
        Assert.Equal(deviceId.ToString(), ownerPayload["deviceId"]?.ToString());
        Assert.Null(ownerPayload["userId"]);
        Assert.Null(ownerPayload["actorUserId"]);
        Assert.False(intruderReceived);
    }

    private static TaskCompletionSource<JsonObject> AwaitUpdate(HubConnection connection, string expectedType)
    {
        var update = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == expectedType)
                update.TrySetResult(data);
        });
        return update;
    }

    private static void AssertInvalidation(JsonObject payload, Guid deviceId, string change, string resourceProperty, Guid resourceId)
    {
        Assert.Equal(deviceId.ToString(), payload["deviceId"]?.ToString());
        Assert.Equal(resourceId.ToString(), payload[resourceProperty]?.ToString());
        Assert.Equal(change, payload["change"]?.ToString());
        Assert.NotNull(payload["eventId"]);
        Assert.NotNull(payload["occurredAtUtc"]);
    }
}
