using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Devices.Api.Operations.GetOperation;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.Automations.EndTests.Mqtt;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TriggerAutomationFromDeviceTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    [Fact]
    public async Task TriggerAutomationFromDevice()
    {
        // Arrange
        const bool expectedResultValue = true;
        var client = CreateClient();

        var guids = await BaseAutomationGuids();

        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();
        
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);

        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"]) };

        var results = new List<PostResultItemRequest>() { CreateResult(guids["result"], JsonValue.Create(expectedResultValue)) };

        await PostAutomation(guids["home"], conditions, results);

        // Act
        var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var dataSourceContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await dataSourceContext.Operations
            .Include(x => x.DataReference)
            .Where(x => x.Id == guids["condition"])
            .FirstOrDefaultAsync();
        
        Assert.NotNull(operation);

        await messageBus.Publish(new MessageReceivedFromDeviceEvent()
        {
            BrokerId = guids["broker"],
            SubscribtionId = operation.DataReference.DataSourceDataReferenceId,
            Payload = "{\"value\": true}"
        });

        // Take time for automation service
        Thread.Sleep(2000);
        await AuthorizeClientAsUser(client);
        
        // Assert
        await CheckIfBooleanAutomationResultSaved(guids["result"], expectedResultValue);

        
        Assert.True(connection.IsSuccess);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        

        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
}