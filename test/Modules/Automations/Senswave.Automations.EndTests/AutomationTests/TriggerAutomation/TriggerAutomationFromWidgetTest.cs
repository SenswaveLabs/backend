using System.Net;
using System.Text.Json;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet.Client;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Infrastructure;
using Senswave.DataSources.BrokerConnection.Features.Start;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.DataSources.Domain.Brokers.Brokers.Enums;
using Senswave.DataSources.Infrastructure;
using Senswave.Devices.EndTests.Widgets.Action;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.DataSource.BrokerConnection.Events;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.Extensions;
using Senswave.TestInfrastructure.Fixtures.Mqtt;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models;
using Xunit;

namespace Senswave.Automations.EndTests.AutomationTests.TriggerAutomation;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class TriggerAutomationFromWidgetTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{

    private readonly string _conditionTopic = "condition";
    private readonly string _resultTopic = "result";
    
    [Fact]
    public async Task TriggerAutomationFromWidget()
    {
        // Arrange
        var client = CreateClient();
    
        var guids = await BaseAutomationGuids(_conditionTopic, _resultTopic);
        
        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
        var clients = Services.GetRequiredService<IClientService>();
    
        var action = new ActionRequest
        {
            Value = "true"
        }.Serialize();
    
    
        await testHarrness.Start();
        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);
        
        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"])};
    
        var results = new List<PostResultItemRequest>(){ CreateResult(guids["result"], "true") };
    
        var automation = await PostAutomation(guids["home"], conditions, results, "Automation-Test-Widget");
        
        // Act
        await AuthorizeClientAsUser(client);
        var response = await client.PostAsync($"{_baseWidgetsPath}/{guids["widget"]}/action", action);
        
        // Take time for automation service
        Thread.Sleep(2000);
        var resultOperationConfirm = await client.GetAsync($"{_baseOperationsPath}/{guids["result"]}");
        var operationValueDto =
            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm.Content.ReadAsStringAsync());
        
        // Assert
        Assert.True(connection.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
        Assert.NotNull(operationValueDto);
        Assert.Equal("true", operationValueDto.Value);
       
        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
        await testHarrness.Stop();
    }
}