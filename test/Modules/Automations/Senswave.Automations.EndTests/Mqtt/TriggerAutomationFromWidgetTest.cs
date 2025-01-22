//using System.Net;
//using System.Text.Json;
//using MassTransit.Testing;
//using Microsoft.Extensions.DependencyInjection;
//using Senswave.DataSources.BrokerConnection.Services;
//using Senswave.Devices.EndTests.Models;
//using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
//using Senswave.Integration.DataTransfer.PublishMessageToDevice;
//using Senswave.TestInfrastructure.Extensions;
//using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
//using Senswave.TestInfrastructure.TestSetup.Models;
//using Xunit;

//namespace Senswave.Automations.EndTests.Mqtt;

//[Collection("Mqtt E2E Tests Collection")]
//[Trait("Collection", "MqttEndTest")]
//public class TriggerAutomationFromWidgetTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
//{
//    [Fact]
//    public async Task TriggerAutomationFromWidget()
//    {
//        // Arrange
//        var client = CreateClient();

//        var guids = await BaseAutomationGuids();

//        var testHarrness = Factory.Server.Services.GetService<ITestHarness>()!;
//        var clients = Services.GetRequiredService<IClientService>();

//        var action = new ActionRequest
//        {
//            Value = "true"
//        }.Serialize();


//        await testHarrness.Start();
//        await StartBrokerClient(guids["broker"]);
//        var connection = clients.GetClient(guids["broker"]);

//        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"]) };

//        var results = new List<PostResultItemRequest>() { CreateResult(guids["result"], "true") };

//        var automation = await PostAutomation(guids["home"], conditions, results);

//        // Act
//        await AuthorizeClientAsUser(client);
//        var response = await client.PostAsync($"{Paths.WidgetsPath}/{guids["widget"]}/action", action);

//        // Take time for automation service
//        Thread.Sleep(2000);
//        var resultOperationConfirm = await client.GetAsync($"{Paths.OperationsPath}/{guids["result"]}");
//        var operationValueDto =
//            JsonSerializer.Deserialize<GetOperationResponse>(await resultOperationConfirm.Content.ReadAsStringAsync());

//        // Assert
//        Assert.True(connection.IsSuccess);
//        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
//        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
//        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());
//        Assert.NotNull(operationValueDto);
//        Assert.Equal("true", operationValueDto.Value);

//        //Cleanup
//        await StopBrokerClientInternal(guids["broker"]);
//        await testHarrness.Stop();
//    }
//}