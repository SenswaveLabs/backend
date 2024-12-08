using System.Net;
using System.Text.Json;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Devices.EndTests.Widgets.Action;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.TriggerAutomation;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TriggerAutomationFromAutomationTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    private readonly string _conditionTopic = "condition";
    private readonly string _resultTopic = "result";
    
    
    [Fact]
    public async Task AutomationTriggerOtherAutomation()
    {
        // Arrange
        var resultValue = "true";
        var client = CreateClient();
    
        var guids = await BaseAutomationGuids(_conditionTopic, _resultTopic);
        
        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();
    
        var conditionAction = new ActionRequest
        {
            Value = "true"
        }.Serialize();
        
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);
        
        var conditions1 = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"])};
    
        var results1 = new List<PostResultItemRequest>(){ CreateResult(guids["result"], "true") };
        
        var secondResultTopic = "result/second";
        var resultsOperation2 = await PostBooleanOperation(guids["device"], secondResultTopic);
        
        var conditions2 = new List<PostConditionItemRequest>() { CreateCondition(guids["result"])};
    
        var results2 = new List<PostResultItemRequest>() { CreateResult(resultsOperation2, "true") }; 
        
        var automation1 = await PostAutomation(guids["home"], conditions1, results1, "Automation-Test-Automation1");
        var automation2 = await PostAutomation(guids["home"], conditions2, results2, "Automation-Test-Automation2");
        
        // Act
        await AuthorizeClientAsUser(client);
        // Send Action Value to trigger first Automation
        var conditionResponse = await client.PostAsync($"{_baseWidgetsPath}/{guids["widget"]}/action", conditionAction);
        
        // Take time for automation service
        Thread.Sleep(2000);
        var resultOperationConfirm1 = await client.GetAsync($"{_baseOperationsPath}/{guids["result"]}");
        var operationValueDto1 =
            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm1.Content.ReadAsStringAsync());
        
        var resultOperationConfirm2 = await client.GetAsync($"{_baseOperationsPath}/{results2}");
        var operationValueDto2 =
            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm1.Content.ReadAsStringAsync());
        
        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, conditionResponse.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.NotNull(operationValueDto1);
        Assert.Equal(resultValue, operationValueDto1.Value);
        Assert.Equal(resultValue, operationValueDto2.Value);
        
        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
    
}