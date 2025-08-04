using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Devices.Api.Operations.GetOperation;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.Automations.EndTests.Mqtt;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TriggerAutomationFromWidgetTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task TriggerAutomationFromWidget()
    {
        // Arrange
        const bool expectedResult = true;
        var client = CreateClient();

        var guids = await BaseAutomationGuids();

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();

        var action = RequestFactory.CreateActionRequest(value: true).Serialize();
            
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);

        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"]) };

        var results = new List<PostResultItemRequest>() { CreateResult(guids["result"], JsonValue.Create(expectedResult)) };

        await PostAutomation(guids["home"], conditions, results);

        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{Paths.WidgetsPath}/{guids["widget"]}/action", action);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        // Take time for automation service
        Thread.Sleep(2000);

        // Assert
        await CheckIfBooleanAutomationResultSaved(guids["result"], expectedResult);

        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());

        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
}