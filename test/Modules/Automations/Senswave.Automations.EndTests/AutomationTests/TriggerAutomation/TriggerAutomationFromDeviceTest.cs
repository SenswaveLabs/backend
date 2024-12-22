using System.Text.Json;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.TriggerAutomation;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TriggerAutomationFromDeviceTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    
    private readonly string _conditionTopic = "condition";
    private readonly string _resultTopic = "result";
    
    [Fact]
    public async Task TriggerAutomationFromDevice()
    {
        // Arrange
        var client = CreateClient();
    
        var guids = await BaseAutomationGuids(_conditionTopic, _resultTopic);
        
        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();
        
    
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);
        
        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"])};
    
        var results = new List<PostResultItemRequest>(){ CreateResult(guids["result"], "true") };
    
        var automation = await PostAutomation(guids["home"], conditions, results, "Automation-Test-Device");
        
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
        var resultOperationConfirm = await client.GetAsync($"{_baseOperationsPath}/{guids["result"]}");
        var operationValueDto =
            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm.Content.ReadAsStringAsync());
        
        // Assert
        Assert.True(connection.IsSuccess);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.NotNull(operationValueDto);
        Assert.Equal("true", operationValueDto.Value);
        
        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
}