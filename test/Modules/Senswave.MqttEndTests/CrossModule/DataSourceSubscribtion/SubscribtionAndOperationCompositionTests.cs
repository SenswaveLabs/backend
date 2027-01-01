using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.CrossModule.DataSourceSubscribtion;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class SubscribtionAndOperationCompositionTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task DynamicallySubscribedToTopic()
    {
        // Arrange
        var client = await CreateUser();
        var connection = await client.ToSignalR(CreateHandler());

        var initialized = false;
        connection.On("Initialized", () =>
        {
            initialized = true;
        });

        var updates = LiveUpdatesRecorder.Attach(connection);

        using var scope = Factory.Server.Services.CreateScope();

        var devicesContext = scope.ServiceProvider.GetService<DevicesContext>()!;
        var dataSourcesContext = scope.ServiceProvider.GetService<DataSourcesContext>()!;

        var brokerClient = await StartSepareateBrokerClient();

        // Act
        await connection.StartAsync();

        var broker = await PostMqttBroker();
        await StartBrokerClient(broker);

        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        await connection.InvokeAsync("Initialize", home.ToString());

        var booleanOperation = await PostBooleanOperation(device);
        var widget = await PostBooleanButtonWidget(booleanOperation);
        await PatchDeviceWithSwitchTile(device, booleanOperation);

        var operation = await devicesContext.Operations
            .FirstAsync(x => x.Id == booleanOperation);

        var subscribtion = await dataSourcesContext.Subscribtions
            .FirstAsync(x => x.Id == operation.DataPointId!.Value);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(subscribtion.Topic)
            .WithPayload(/*lang=json,strict*/ "{\"value\":true}")
            .Build();

        await brokerClient.PublishAsync(message, default);

        var clients = Services.GetRequiredService<IClientService>();
        var brokerConnection = clients.GetClient(broker);

        var widgetsUpdate = await updates.WaitFor("widgetsActionUpdate");
        await updates.WaitFor("deviceTileActionUpdate");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(initialized);
        Assert.Equal(1, updates.Count("widgetsActionUpdate"));
        Assert.Single(widgetsUpdate["items"]!.AsArray());
        Assert.Equal(1, updates.Count("deviceTileActionUpdate"));

        // Cleanup
        await MqttHelpers.Cleanup(brokerClient);
    }

    [Fact]
    public async Task OperationLinkedToNewSubscribtionReceivesMessages()
    {
        // Arrange
        var client = await CreateUser();
        using var scope = Factory.Server.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var dataSourcesContext = scope.ServiceProvider.GetRequiredService<DataSourcesContext>();

        var brokerClient = await StartSepareateBrokerClient();
        var broker = await PostMqttBroker();
        await StartBrokerClient(broker);
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var operation = await PostBooleanOperation(device);
        var oldSubscribtionId = await devicesContext.Operations
            .Where(x => x.Id == operation)
            .Select(x => x.DataPointId!.Value)
            .FirstAsync();

        var deleteResponse = await client.DeleteAsync(Paths.SubscribtionPath(broker, oldSubscribtionId));
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var newSubscribtionId = await Tests.PostSubscribtion(CreateClient(), broker);
        var topic = await dataSourcesContext.Subscribtions
            .Where(x => x.Id == newSubscribtionId)
            .Select(x => x.Topic)
            .FirstAsync();
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(/*lang=json,strict*/ "{\"value\":true}")
            .Build();

        // Act
        var relink = new JsonObject { ["dataPointId"] = newSubscribtionId };
        var relinkResponse = await client.PatchAsync($"{Paths.OperationsPath}/{operation}", relink.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, relinkResponse.StatusCode);

        // The worker subscribes in the background, so the device sends until the value arrives.
        await Wait.Until(async cancellationToken =>
        {
            await brokerClient.PublishAsync(message, cancellationToken);
            return await devicesContext.OperationValues.AnyAsync(x => x.OperationId == operation, cancellationToken);
        }, "the operation to receive a value from the new subscription");

        // Cleanup
        await MqttHelpers.Cleanup(brokerClient);
    }
}
