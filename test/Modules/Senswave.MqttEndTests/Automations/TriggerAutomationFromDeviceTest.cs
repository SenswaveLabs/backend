using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.BrokerConnection.Interfaces;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.Automations.TriggerOperationEvent;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.Devices;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.Automations;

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

        await StartBrokerClient(guids["broker"]);
        var connection = clients.GetClient(guids["broker"]);

        var conditions = new List<PostConditionItemRequest>() { CreateCondition(guids["condition"]) };

        var results = new List<PostResultItemRequest>() { CreateResult(guids["result"], JsonValue.Create(expectedResultValue)) };

        await PostAutomation(guids["home"], conditions, results);

        // Act
        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var dataSourceContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await dataSourceContext.Operations
            .Where(x => x.Id == guids["condition"])
            .FirstOrDefaultAsync();

        Assert.NotNull(operation);

        await messageBus.Publish(new MessageReceivedFromDeviceEvent()
        {
            BrokerId = guids["broker"],
            SubscribtionId = operation.DataPointId!.Value,
            Payload = /*lang=json,strict*/ "{\"value\": true}"
        });

        await AuthorizeClientAsUser(client);

        // Assert
        await CheckIfBooleanAutomationResultSaved(guids["result"], expectedResultValue);


        Assert.True(connection.IsSuccess);
        Assert.True(testHarrness.Consumed.Select<PublishMessageToDeviceRequest>().Any());
        Assert.True(testHarrness.Consumed.Select<PublishMessageRequest>().Any());


        //Cleanup
        await StopBrokerClientInternal(guids["broker"]);
    }

    [Fact]
    public async Task NumberConditionTriggersAutomationWhenValueIsInsideRange()
    {
        // Arrange
        const int expectedResultValue = 50;
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var conditionOperation = await PostIntegerRangedOperation(deviceId);
        var resultsOperation = await PostIntegerRangedOperation(deviceId);

        var conditions = new List<PostConditionItemRequest>
        {
            CreateCondition(conditionOperation, "Number", new JsonObject { ["min"] = 20, ["max"] = 25 })
        };
        var results = new List<PostResultItemRequest>
        {
            CreateResult(resultsOperation, JsonValue.Create(expectedResultValue))
        };
        await PostAutomation(home, conditions, results);
        await StartBrokerClient(broker);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await devicesContext.Operations
            .FirstAsync(x => x.Id == conditionOperation);

        // Act
        await messageBus.Publish(new MessageReceivedFromDeviceEvent()
        {
            BrokerId = broker,
            SubscribtionId = operation.DataPointId!.Value,
            Payload = /*lang=json,strict*/ "{\"value\": 22}"
        });

        await Task.Delay(4000);

        var resultOperation = await devicesContext.Operations
            .Include(x => x.Values)
            .FirstAsync(x => x.Id == resultsOperation);

        // Assert
        Assert.Single(resultOperation.Values);
        var value = resultOperation.Values.First().Value;
        Assert.Equal(JsonValueKind.Number, value.AsValue().GetValueKind());
        Assert.Equal(expectedResultValue, value.GetValue<int>());

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task AutomationTriggeredFromDeviceWhenOnline()
    {
        // Arrange
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var conditionOperation = await PostBooleanOperation(deviceId);
        var resultsOperation = await PostBooleanOperation(deviceId);
        var presenceOperation = await PostBooleanOperation(deviceId);

        await PatchDeviceWithBooleanPresence(deviceId, presenceOperation);

        var conditions = new List<PostConditionItemRequest>() { CreateCondition(conditionOperation) };
        var results = new List<PostResultItemRequest>() { CreateResult(resultsOperation, JsonValue.Create(false)) };
        await PostAutomation(home, conditions, results);
        await StartBrokerClient(broker);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var dataSourceContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var conditionOp = await dataSourceContext.Operations
            .Where(x => x.Id == conditionOperation)
            .FirstOrDefaultAsync();

        Assert.NotNull(conditionOp);

        // Act
        await SetPresenceOperationValue(presenceOperation, true);
        await messageBus.Publish(new MessageReceivedFromDeviceEvent()
        {
            BrokerId = broker,
            SubscribtionId = conditionOp.DataPointId!.Value,
            Payload = /*lang=json,strict*/ "{\"value\": true}"
        });

        var resultOp = await WaitForOperationValues(resultsOperation);

        // Assert
        Assert.Single(resultOp.Values);
        Assert.Equal(JsonValueKind.False, resultOp.Values.First().Value.AsValue().GetValueKind());

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task ResultsOfManyDevicesAreSentAndAnnouncedSeparately()
    {
        // Arrange
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);

        var onlineDevice = await PostDevice(home);
        var tileOperation = await PostBooleanOperation(onlineDevice);
        await PatchDeviceWithSwitchTile(onlineDevice, tileOperation);

        var widgetDevice = await PostDevice(home);
        var widgetOperation = await PostBooleanOperation(widgetDevice);
        var widget = await PostSwitchWidget(widgetOperation);

        var offlineDevice = await PostDevice(home);
        var presenceOperation = await PostBooleanOperation(offlineDevice);
        var offlineOperation = await PostBooleanOperation(offlineDevice);
        await PatchDeviceWithBooleanPresence(offlineDevice, presenceOperation);
        await SetPresenceOperationValue(presenceOperation, false);

        await StartBrokerClient(broker);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var harness = Factory.Server.Services.GetRequiredService<ITestHarness>();

        // Act
        await messageBus.Publish(new ExternalDeviceActionRequest
        {
            OperationsWithValues =
            [
                new TriggerOperationWithValue { OperationId = offlineOperation, Value = JsonValue.Create(true) },
                new TriggerOperationWithValue { OperationId = Guid.NewGuid(), Value = JsonValue.Create(true) },
                new TriggerOperationWithValue { OperationId = tileOperation, Value = JsonValue.Create(true) },
                new TriggerOperationWithValue { OperationId = widgetOperation, Value = JsonValue.Create(false) }
            ]
        });
        await Wait.Until(
            () => harness.Published.Select<WidgetActionEvent>().Any(x => x.Context.Message.DeviceId == widgetDevice),
            "the widget event of the last result");

        // Assert
        Assert.True((await WaitForOperationValues(tileOperation)).Values.Single().Value.GetValue<bool>());
        Assert.False((await WaitForOperationValues(widgetOperation)).Values.Single().Value.GetValue<bool>());

        var offlineHasValues = await scope.ServiceProvider.GetRequiredService<DevicesContext>().OperationValues
            .AnyAsync(x => x.OperationId == offlineOperation);
        Assert.False(offlineHasValues);

        var widgetEvent = Assert.Single(harness.Published.Select<WidgetActionEvent>(), x => x.Context.Message.DeviceId == widgetDevice);
        Assert.Equal([widget], widgetEvent.Context.Message.WidgetIds);
        Assert.Single(harness.Published.Select<DeviceTileActionEvent>(), x => x.Context.Message.DeviceId == onlineDevice);
        Assert.DoesNotContain(harness.Published.Select<DeviceTileActionEvent>(), x => x.Context.Message.DeviceId == widgetDevice);

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task AutomationNotTriggeredFromDeviceWhenOffline()
    {
        // Arrange
        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var deviceId = await PostDevice(home);
        var conditionOperation = await PostBooleanOperation(deviceId);
        var resultsOperation = await PostBooleanOperation(deviceId);
        var presenceOperation = await PostBooleanOperation(deviceId);

        await PatchDeviceWithBooleanPresence(deviceId, presenceOperation);

        var conditions = new List<PostConditionItemRequest>() { CreateCondition(conditionOperation) };
        var results = new List<PostResultItemRequest>() { CreateResult(resultsOperation, JsonValue.Create(false)) };
        await PostAutomation(home, conditions, results);
        await StartBrokerClient(broker);

        using var scope = Factory.Services.CreateScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        var assertContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // This is the value that would be sent by the automation after processing,
        // but in the meantime the device turns off so we cannot send it normally
        var request = new ExternalDeviceActionRequest
        {
            OperationsWithValues =
            [
                new TriggerOperationWithValue
                {
                    OperationId = resultsOperation,
                    Value = JsonValue.Create(false)
                }
            ]
        };

        // Act
        await SetPresenceOperationValue(presenceOperation, false);
        await Task.Delay(1000);

        await messageBus.Publish(request);

        await Task.Delay(4000);

        var resultOp = await assertContext.Operations
            .Include(x => x.Values)
            .Where(v => v.Id == resultsOperation)
            .FirstAsync();

        // Assert
        Assert.Empty(resultOp.Values);

        // Cleanup
        await StopBrokerClientInternal(broker);
    }
}
