using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.Integration.DataTransfer.Devices;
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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act: Publish update for old home's device A
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceA });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: deviceA update should NOT be received
        Assert.DoesNotContain(deviceA, receivedTileUpdates);

        // Act: Publish update for new home's device B
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: deviceB update SHOULD be received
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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act: Publish update for old home's device A
        await messageBus.Publish(new DevicePresenceEvent { DeviceId = deviceA });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: deviceA update should NOT be received
        Assert.DoesNotContain(deviceA, receivedPresenceUpdates);

        // Act: Publish update for new home's device B
        await messageBus.Publish(new DevicePresenceEvent { DeviceId = deviceB });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: deviceB update SHOULD be received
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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Switch to Home B
        await connection.InvokeAsync("Initialize", homeB.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act: Publish update for old home's DataSource A
        await messageBus.Publish(new DataSourceStateEvent { DataSourceId = brokerA, State = "Working" });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: brokerA update should NOT be received
        Assert.DoesNotContain(brokerA, receivedDataSourceUpdates);

        // Act: Publish update for new home's DataSource B
        await messageBus.Publish(new DataSourceStateEvent { DataSourceId = brokerB, State = "Working" });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert: brokerB update SHOULD be received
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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        Assert.True(failedToInit);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // 2. Attempt to switch to inaccessible Home B (fails)
        await connection.InvokeAsync("Initialize", homeB.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        Assert.True(failedToInit);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // 3. Publish event for device A -> should STILL be received because Home A subscription was preserved
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceA });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);
        Assert.Contains(deviceA, receivedUpdates);

        // 4. Publish event for device B -> should NOT be received
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);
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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Add device2 to the same home
        var device2 = await PostDevice(home);

        // Re-initialize same home to refresh device subscriptions
        await connection.InvokeAsync("Initialize", home.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act: Publish event for newly added device2
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = device2 });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = device });
        await messageBus.Publish(new DevicePresenceEvent { DeviceId = device });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Switch to Home B (which shares the same DataSource)
        await connection.InvokeAsync("Initialize", homeB.ToString());
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act: Publish updates
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceA });
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await messageBus.Publish(new DataSourceStateEvent { DataSourceId = sharedBroker, State = "Working" });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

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
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceA });
        await messageBus.Publish(new DeviceTileActionEvent { DeviceId = deviceB });
        await Task.Delay(LiveUpdatesTestDefaults.DefaultTimeout);

        // Assert
        Assert.DoesNotContain(deviceA, receivedUpdates);
        Assert.Contains(deviceB, receivedUpdates);
    }
}
