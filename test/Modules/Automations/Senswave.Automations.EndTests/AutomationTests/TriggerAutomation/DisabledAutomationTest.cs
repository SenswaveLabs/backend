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
public class DisabledAutomationTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    private readonly string _conditionTopic = "condition";
    private readonly string _resultTopic = "result";
    
    [Fact]
    public async Task DisabledAutomationCanNotBeTriggered()
    {
        // Arrange
        var resultValue = "false";
        var client = CreateClient();
    
        var guids = await BaseAutomationGuids(_conditionTopic, _resultTopic);
        
        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();
    
        var conditionAction = new ActionRequest
        {
            Value = "true"
        }.Serialize();
    
        var resultAction = new ActionRequest
        {
            Value = resultValue
        }.Serialize();
        var resultWidget = await PostSwitchWidget(guids["result"], guids["dashboard"]);
    
    
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);
        
        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"])};
    
        var results = new List<PostResultItemRequest>(){ CreateResult(guids["result"], "true") };
        
        var automation = await PostAutomation(guids["home"], conditions, results, "Automation-Test-Disabled");
        
        // TODO: Change it to endpoint aftet implementing patch automation or enable automation
        var scope = Factory.Services.CreateScope();
        var automationContext = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automationObj = await automationContext.Automations
            .Where(x => x.Id == automation)
            .FirstOrDefaultAsync();
        automationObj!.IsEnabled = false;
        await automationContext.SaveChangesAsync();
        
        // Act
        await AuthorizeClientAsUser(client);
        var resultResponse = await client.PostAsync($"{_baseWidgetsPath}/{resultWidget}/action", resultAction);
        var conditionResponse = await client.PostAsync($"{_baseWidgetsPath}/{guids["widget"]}/action", conditionAction);
        
        // Take time for automation service
        Thread.Sleep(2000);
        var resultOperationConfirm = await client.GetAsync($"{_baseOperationsPath}/{guids["result"]}");
        var operationValueDto =
            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm.Content.ReadAsStringAsync());
        
        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, conditionResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resultResponse.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.NotNull(operationValueDto);
        Assert.Equal(resultValue, operationValueDto.Value);
        
        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
}