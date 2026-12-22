using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.DataTransfer.DataSourceState;
using Senswave.LiveUpdates.Api.Events.DataSources;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.LiveUpdates.DataSources;

[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class DataSourceUpdatesTests(BaseTestEnvironment factory) : BaseSignalRFeatureTest(factory)
{
    public static List<object[]> ValidHomeSharingTypes => HomePriviliges;

    [Fact]
    public async Task UserReceivesDataSourceStateUpdate()
    {
        // Arrange
        var resultData = new JsonObject();
        var (_, connection, brokerId, homeId, deviceId) = await InitializeSignalR();
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            resultData = data;
        });

        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        var message = new DataSourceStateEvent
        {
            OccurredAtUtc = Time.GetUtcNow().UtcDateTime,
            DataSourceId = brokerId,
            State = "Stopped"
        };

        // Act
        await service.Publish(message);
        await Wait.Until(() => resultData.ContainsKey("state"), "data source state update");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.Equal(brokerId.ToString(), resultData["dataSourceId"]?.ToString());
        Assert.Equal("Stopped", resultData["state"]?.ToString());
    }

    [Fact]
    public async Task OwnerReceivesTopologyUpdateOnAllConnectionsWithoutHomeInitialization()
    {
        var firstClient = CreateUnauthorizedClient();
        var secondClient = CreateUnauthorizedClient();
        var firstConnection = await firstClient.ToSignalR(CreateHandler());
        var secondConnection = await secondClient.ToSignalR(CreateHandler());
        var firstUpdate = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        var secondUpdate = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);

        firstConnection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == DataSourcesLiveEventNames.DataSourcesTopologyUpdate)
                firstUpdate.TrySetResult(data);
        });
        secondConnection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == DataSourcesLiveEventNames.DataSourcesTopologyUpdate)
                secondUpdate.TrySetResult(data);
        });

        await firstConnection.StartAsync();
        await secondConnection.StartAsync();

        var brokerId = await firstClient.PostDataSourceBroker();
        var firstPayload = await firstUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));
        var secondPayload = await secondUpdate.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(brokerId.ToString(), firstPayload["dataSourceId"]?.ToString());
        Assert.Equal("Created", firstPayload["change"]?.ToString());
        Assert.Equal(brokerId.ToString(), secondPayload["dataSourceId"]?.ToString());
        Assert.Equal(firstPayload["eventId"]?.ToString(), secondPayload["eventId"]?.ToString());
    }

    [Fact]
    public async Task HomeSubscriberReceivesDataSourceMetadataInvalidation()
    {
        var (_, connection, brokerId, _, _) = await InitializeSignalR();
        var update = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == DataSourcesLiveEventNames.DataSourceMetadataUpdate)
                update.TrySetResult(data);
        });

        using var scope = Factory.Services.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        await bus.Publish(new DataSourceChangedEvent
        {
            OccurredAtUtc = Time.GetUtcNow().UtcDateTime,
            DataSourceId = brokerId,
            OwnerId = Guid.NewGuid(),
            Resource = DataSourceChangeResource.Metadata,
            Change = DataSourceChangeKind.Updated,
        });

        var payload = await update.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(brokerId.ToString(), payload["dataSourceId"]?.ToString());
        Assert.NotNull(payload["eventId"]);
        Assert.Null(payload["ownerId"]);
    }

    [Theory]
    [MemberData(nameof(ValidHomeSharingTypes))]
    public async Task FriendReceivesDataSourceStateUpdates(string sharingType)
    {
        // Arrange
        var resultData = new JsonObject();
        var (_, connection, brokerId, homeId, deviceId) = await InitializeSignalR();
        await PrepareHomeSharingForAdmin(homeId, sharingType);
        connection.On<string, JsonObject>("Update", (actionName, data) =>
        {
            resultData = data;
        });

        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        var message = new DataSourceStateEvent
        {
            OccurredAtUtc = Time.GetUtcNow().UtcDateTime,
            DataSourceId = brokerId,
            State = "Working"
        };

        // Act
        await service.Publish(message);
        await Wait.Until(() => resultData.ContainsKey("state"), "data source state update");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.Equal(brokerId.ToString(), resultData["dataSourceId"]?.ToString());
        Assert.Equal("Working", resultData["state"]?.ToString());
    }

    [Fact]
    public async Task HomeSubscriberReceivesSessionListInvalidation()
    {
        var (_, connection, brokerId, _, _) = await InitializeSignalR();
        var update = new TaskCompletionSource<JsonObject>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string, JsonObject>("Update", (updateType, data) =>
        {
            if (updateType == DataSourcesLiveEventNames.DataSourceSessionsUpdate)
                update.TrySetResult(data);
        });

        var sessionId = Guid.NewGuid();
        using var scope = Factory.Services.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        await bus.Publish(new DataSourceSessionChangedEvent
        {
            OccurredAtUtc = Time.GetUtcNow().UtcDateTime,
            DataSourceId = brokerId,
            OwnerId = Guid.NewGuid(),
            SessionId = sessionId,
            Change = DataSourceSessionChange.Finished,
        });

        var payload = await update.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(brokerId.ToString(), payload["dataSourceId"]?.ToString());
        Assert.Equal(sessionId.ToString(), payload["sessionId"]?.ToString());
        Assert.Equal("Finished", payload["change"]?.ToString());
        Assert.NotNull(payload["eventId"]);
        Assert.Null(payload["ownerId"]);
    }
}
