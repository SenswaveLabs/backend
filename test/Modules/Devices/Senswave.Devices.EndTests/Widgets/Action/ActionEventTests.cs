using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.Action;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;

namespace Senswave.Devices.EndTests.Widgets.Action;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class ActionEventTests(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task EventsAreFired()
    {
        // Arrange
        var client = CreateClient();
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var operationId = await PostBooleanOperation(deviceId);
        var dashboard = await PostDashboard(deviceId);
        var widgetId = await PostSwitchWidget(operationId, dashboard);

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();

        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();


        await testHarrness.Start();
        await StartBrokerClient(broker);
        var connection = clients.GetClient(broker);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{widgetId}/action", action);

        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        //TODO: Investigate
        //Assert.True(testHarrness.IsMessageInSystem<MessageOperationProcessedEvent>(), "Operation processed event was not published.");
        //Assert.True(testHarrness.IsMessageInSystem<WidgetActionEvent>(), "Widget action event was not published.");

        //Cleanup
        await StopBrokerClientInternal(broker);
        await testHarrness.Stop();
    }
}
