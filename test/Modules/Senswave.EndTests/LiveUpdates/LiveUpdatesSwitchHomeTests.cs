using Microsoft.AspNetCore.SignalR.Client;
using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.Integration.DataTransfer.Devices;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.LiveUpdates;

[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class LiveUpdatesSwitchHomeTests(BaseTestEnvironment factory) : BaseSignalRFeatureTest(factory)
{
    [Fact]
    public async Task SwitchingHome_UnsubscribesFromOldHomeAndReceivesNewHomeTileUpdates()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);
        var deviceA = await PostDevice(homeA);

        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);
        var deviceB = await PostDevice(homeB);

        var receivedTileUpdates = new List<Guid>();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (actionName == "deviceTileActionUpdate" && data.ContainsKey("deviceId"))
            {
                receivedTileUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        await connection.StartAsync();

        // Initialize Home A
        await connection.InvokeAsync("Initialize", homeA.ToString());

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());

        // Act: publish for the old home's device A, then for the new home's device B.
        // The first event is handled before the second is published, so an update for it would arrive first.
        await PublishAndWaitUntilConsumed(new DeviceTileActionEvent { DeviceId = deviceA }, e => e.DeviceId == deviceA);
        await Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Wait.Until(() => receivedTileUpdates.Contains(deviceB), "tile update of the new home");

        // Assert
        Assert.DoesNotContain(deviceA, receivedTileUpdates);
        Assert.Contains(deviceB, receivedTileUpdates);
    }

    [Fact]
    public async Task SwitchingHome_UnsubscribesFromOldHomeAndReceivesNewHomePresenceUpdates()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);
        var deviceA = await PostDevice(homeA);

        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);
        var deviceB = await PostDevice(homeB);

        var receivedPresenceUpdates = new List<Guid>();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (actionName == "devicePresenceUpdate" && data.ContainsKey("deviceId"))
            {
                receivedPresenceUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        await connection.StartAsync();

        // Initialize Home A
        await connection.InvokeAsync("Initialize", homeA.ToString());

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());

        // Act: publish for the old home's device A, then for the new home's device B.
        // The first event is handled before the second is published, so an update for it would arrive first.
        await PublishAndWaitUntilConsumed(new DevicePresenceEvent { DeviceId = deviceA }, e => e.DeviceId == deviceA);
        await Publish(new DevicePresenceEvent { DeviceId = deviceB });
        await Wait.Until(() => receivedPresenceUpdates.Contains(deviceB), "presence update of the new home");

        // Assert
        Assert.DoesNotContain(deviceA, receivedPresenceUpdates);
        Assert.Contains(deviceB, receivedPresenceUpdates);
    }

    [Fact]
    public async Task SwitchingHome_UnsubscribesFromOldDataSourceAndReceivesNewDataSourceUpdates()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);

        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);

        var receivedDataSourceUpdates = new List<Guid>();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (actionName == "dataSourceStateUpdate" && data.ContainsKey("dataSourceId"))
            {
                receivedDataSourceUpdates.Add(Guid.Parse(data["dataSourceId"]!.ToString()));
            }
        });

        await connection.StartAsync();

        // Initialize Home A
        await connection.InvokeAsync("Initialize", homeA.ToString());

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());

        // Act: publish for the old home's DataSource A, then for the new home's DataSource B.
        // The first event is handled before the second is published, so an update for it would arrive first.
        await PublishAndWaitUntilConsumed(new DataSourceStateEvent { OccurredAtUtc = Time.GetUtcNow().UtcDateTime, DataSourceId = brokerA, State = "Working" }, e => e.DataSourceId == brokerA);
        await Publish(new DataSourceStateEvent { OccurredAtUtc = Time.GetUtcNow().UtcDateTime, DataSourceId = brokerB, State = "Working" });
        await Wait.Until(() => receivedDataSourceUpdates.Contains(brokerB), "data source update of the new home");

        // Assert
        Assert.DoesNotContain(brokerA, receivedDataSourceUpdates);
        Assert.Contains(brokerB, receivedDataSourceUpdates);
    }

    [Fact]
    public async Task InaccessibleHomeSwitch_ReturnsFailedToInitializeAndDoesNotReceiveItsEvents()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);
        var deviceA = await PostDevice(homeA);

        // Home B is created by user, but client will connect as admin (who has no access to homeB)
        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);
        var deviceB = await PostDevice(homeB);

        var receivedUpdates = new List<Guid>();
        var failedToInit = false;

        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsIntruder(client);
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: true); // intruder token

        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (data.ContainsKey("deviceId"))
            {
                receivedUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        connection.On<string>("FailedToInitialize", _ =>
        {
            failedToInit = true;
        });

        await connection.StartAsync();

        // Act: Attempt to initialize inaccessible Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());

        await Wait.Until(() => failedToInit, "FailedToInitialize for home B");

        await PublishAndWaitUntilConsumed(new DeviceTileActionEvent { DeviceId = deviceB }, e => e.DeviceId == deviceB);

        // Assert: No events received for deviceB
        Assert.DoesNotContain(deviceB, receivedUpdates);
    }

    [Fact]
    public async Task FailedSwitchToInaccessibleHome_PreservesExistingHomeASubscriptionAndReceivesItsEvents()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);
        var deviceA = await PostDevice(homeA);

        // Share Home A with admin
        await PrepareHomeSharingForAdmin(homeA, "Display");

        // Home B is NOT shared with admin
        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);
        var deviceB = await PostDevice(homeB);

        var receivedUpdates = new List<Guid>();
        var failedToInit = false;

        var client = CreateUnauthorizedClient();
        await AuthorizeClientAsAdmin(client);
        var connection = await client.ToSignalR(CreateHandler(), useAdmin: true);

        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (data.ContainsKey("deviceId"))
            {
                receivedUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        connection.On<string>("FailedToInitialize", _ =>
        {
            failedToInit = true;
        });

        await connection.StartAsync();

        // 1. Initialize Home A (succeeds)
        await connection.InvokeAsync("Initialize", homeA.ToString());

        // 2. Attempt to switch to inaccessible Home B (fails)
        await connection.InvokeAsync("Initialize", homeB.ToString());

        await Wait.Until(() => failedToInit, "FailedToInitialize for home B");

        // 3. Publish event for device B -> should NOT be received.
        //    It is handled before device A's event is published, so it would arrive first.
        await PublishAndWaitUntilConsumed(new DeviceTileActionEvent { DeviceId = deviceB }, e => e.DeviceId == deviceB);

        // 4. Publish event for device A -> should STILL be received because Home A subscription was preserved
        await Publish(new DeviceTileActionEvent { DeviceId = deviceA });
        await Wait.Until(() => receivedUpdates.Contains(deviceA), "tile update of device A");

        Assert.Contains(deviceA, receivedUpdates);
        Assert.DoesNotContain(deviceB, receivedUpdates);
    }

    [Fact]
    public async Task ReinitializeSameHome_RefreshesDeviceGroupsWhenDeviceAdded()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device1 = await PostDevice(home);

        var receivedUpdates = new List<Guid>();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (data.ContainsKey("deviceId"))
            {
                receivedUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        await connection.StartAsync();

        // Initial initialize with device1
        await connection.InvokeAsync("Initialize", home.ToString());

        // Add device2 to the same home
        var device2 = await PostDevice(home);

        // Re-initialize same home to refresh device subscriptions
        await connection.InvokeAsync("Initialize", home.ToString());

        // Act: Publish event for newly added device2
        await Publish(new DeviceTileActionEvent { DeviceId = device2 });
        await Wait.Until(() => receivedUpdates.Contains(device2), "tile update of device 2");

        // Assert: device2 update SHOULD be received
        Assert.Contains(device2, receivedUpdates);
    }

    [Fact]
    public async Task UpdateEvents_ContainOnlyDeviceIdAndNoFullState()
    {
        // Arrange
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);

        JsonObject? tileEventPayload = null;
        JsonObject? presenceEventPayload = null;

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (actionName == "deviceTileActionUpdate")
            {
                tileEventPayload = data;
            }
            else if (actionName == "devicePresenceUpdate")
            {
                presenceEventPayload = data;
            }
        });

        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", home.ToString());

        // Act
        await Publish(new DeviceTileActionEvent { DeviceId = device });
        await Publish(new DevicePresenceEvent { DeviceId = device });
        await Wait.Until(() => tileEventPayload is not null && presenceEventPayload is not null, "tile and presence updates");

        // Assert tile event payload
        Assert.NotNull(tileEventPayload);
        Assert.Single(tileEventPayload);
        Assert.True(tileEventPayload.ContainsKey("deviceId"));
        Assert.Equal(device, Guid.Parse(tileEventPayload["deviceId"]!.ToString()));

        // Assert presence event payload
        Assert.NotNull(presenceEventPayload);
        Assert.Single(presenceEventPayload);
        Assert.True(presenceEventPayload.ContainsKey("deviceId"));
        Assert.Equal(device, Guid.Parse(presenceEventPayload["deviceId"]!.ToString()));
    }

    [Fact]
    public async Task SwitchingHome_WithSharedDataSource_PreservesDataSourceSubscriptionAndReceivesUpdates()
    {
        // Arrange
        var sharedBroker = await PostBroker();

        var homeA = await PostHome();
        await PutBrokerForHome(sharedBroker, homeA);
        var deviceA = await PostDevice(homeA);

        var homeB = await PostHome();
        await AssignDataSourceDirectly(homeB, sharedBroker);
        var deviceB = await PostDevice(homeB);

        var receivedDataSourceUpdates = new List<Guid>();
        var receivedTileUpdates = new List<Guid>();

        var client = CreateUnauthorizedClient();
        var connection = await client.ToSignalR(CreateHandler());
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (actionName == "dataSourceStateUpdate" && data.ContainsKey("dataSourceId"))
            {
                receivedDataSourceUpdates.Add(Guid.Parse(data["dataSourceId"]!.ToString()));
            }
            else if (actionName == "deviceTileActionUpdate" && data.ContainsKey("deviceId"))
            {
                receivedTileUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        await connection.StartAsync();

        // Initialize Home A
        await connection.InvokeAsync("Initialize", homeA.ToString());

        // Switch to Home B (which shares the same DataSource)
        await connection.InvokeAsync("Initialize", homeB.ToString());

        // Act: Publish updates
        await PublishAndWaitUntilConsumed(new DeviceTileActionEvent { DeviceId = deviceA }, e => e.DeviceId == deviceA);
        await Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Publish(new DataSourceStateEvent { OccurredAtUtc = Time.GetUtcNow().UtcDateTime, DataSourceId = sharedBroker, State = "Working" });
        await Wait.Until(
            () => receivedTileUpdates.Contains(deviceB) && receivedDataSourceUpdates.Contains(sharedBroker),
            "tile update of device B and the shared data source update");

        // Assert:
        // 1. deviceA update should NOT be received (unsubscribed on switch)
        Assert.DoesNotContain(deviceA, receivedTileUpdates);

        // 2. deviceB update SHOULD be received (subscribed on switch)
        Assert.Contains(deviceB, receivedTileUpdates);

        // 3. shared DataSource update SHOULD still be received (group membership preserved)
        Assert.Contains(sharedBroker, receivedDataSourceUpdates);
    }

    [Fact]
    public async Task ReconnectionAfterDisconnect_InitializesCleanlyAndReceivesEvents()
    {
        // Arrange
        var brokerA = await PostBroker();
        var homeA = await PostHome();
        await PutBrokerForHome(brokerA, homeA);
        var deviceA = await PostDevice(homeA);

        var brokerB = await PostBroker();
        var homeB = await PostHome();
        await PutBrokerForHome(brokerB, homeB);
        var deviceB = await PostDevice(homeB);

        var client1 = CreateUnauthorizedClient();
        var connection1 = await client1.ToSignalR(CreateHandler());
        await connection1.StartAsync();
        await connection1.InvokeAsync("Initialize", homeA.ToString());

        // Disconnect connection1
        await connection1.StopAsync();
        await connection1.DisposeAsync();

        // Connect new connection (reconnection flow)
        var receivedUpdates = new List<Guid>();
        var client2 = CreateUnauthorizedClient();
        var connection2 = await client2.ToSignalR(CreateHandler());
        connection2.On<string, JsonObject>("Update", (actionName, data) =>
        {
            if (data.ContainsKey("deviceId"))
            {
                receivedUpdates.Add(Guid.Parse(data["deviceId"]!.ToString()));
            }
        });

        await connection2.StartAsync();
        await connection2.InvokeAsync("Initialize", homeB.ToString());

        // Act
        await PublishAndWaitUntilConsumed(new DeviceTileActionEvent { DeviceId = deviceA }, e => e.DeviceId == deviceA);
        await Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Wait.Until(() => receivedUpdates.Contains(deviceB), "tile update of device B");

        // Assert
        Assert.DoesNotContain(deviceA, receivedUpdates);
        Assert.Contains(deviceB, receivedUpdates);
    }
}
