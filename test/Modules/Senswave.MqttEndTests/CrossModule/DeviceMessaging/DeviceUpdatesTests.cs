using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.MqttEndTests.CrossModule.DeviceMessaging;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class DeviceUpdatesTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task DeviceUpdateSendsInformationToUsers()
    {
        // Arrange
        var client = await CreateUser();
        var connection = await client.ToSignalR(CreateHandler());

        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var booleanOperation = await PostBooleanOperation(device);
        var widget = await PostBooleanButtonWidget(booleanOperation);
        await PatchDeviceWithSwitchTile(device, booleanOperation);

        var initialized = false;
        connection.On("Initialized", () =>
        {
            initialized = true;
        });

        var updates = LiveUpdatesRecorder.Attach(connection);

        var clients = Services.GetRequiredService<IClientService>();
        var brokerConnection = clients.GetClient(broker);

        using var scope = Factory.Server.Services.CreateScope();

        var devicesContext = scope.ServiceProvider.GetService<DevicesContext>()!;
        var dataSourcesContext = scope.ServiceProvider.GetService<DataSourcesContext>()!;

        var brokerClient = await StartSepareateBrokerClient();

        // Act
        await connection.StartAsync();
        await connection.InvokeAsync("Initialize", home.ToString());

        await StartBrokerClient(broker);

        var operation = await devicesContext.Operations
            .Include(x => x.DataReference)
            .FirstAsync(x => x.Id == booleanOperation);

        var subscribtion = await dataSourcesContext.Subscribtions
            .FirstAsync(x => x.Id == operation.DataReference!.DataSourceDataReferenceId);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(subscribtion.Topic)
            .WithPayload(/*lang=json,strict*/ "{\"value\":true}")
            .Build();

        await brokerClient.PublishAsync(message, default);

        var widgetsUpdate = await updates.WaitFor("widgetsActionUpdate");
        await updates.WaitFor("deviceTileActionUpdate");
        await updates.WaitFor("dataSourceStateUpdate");

        // Assert
        Assert.Equal(HubConnectionState.Connected, connection.State);
        Assert.True(initialized);
        Assert.Equal(1, updates.Count("widgetsActionUpdate"));
        Assert.Single(widgetsUpdate["items"]!.AsArray());
        Assert.Equal(1, updates.Count("deviceTileActionUpdate"));

        // Cleanup
        await MqttHelpers.Cleanup(brokerClient);
    }
}
