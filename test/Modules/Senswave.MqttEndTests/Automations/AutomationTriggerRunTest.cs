using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.Automations.TriggerOperationEvent;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.Devices.LastOperationValues;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Mqtt;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.MqttEndTests.Automations;

[Collection("Mqtt E2E Tests Collection")]
[Trait("Collection", "MqttEndTest")]
public class AutomationTriggerRunTest(MqttTestEnvironment factory) : MqttFeatureTest(factory)
{
    private static readonly TimeSpan PastCooldown = TimeSpan.FromSeconds(31);

    [Fact]
    public async Task SameValueTwiceRunsOnce()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        // Act
        await Send(setup, setup.Trigger, true);
        Factory.Time.Advance(PastCooldown);
        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(1, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task EveryValueChangeRunsAutomationWithoutConditions()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: false);

        // Act
        await Send(setup, setup.Trigger, true);
        var runsAfterFirstValue = Runs(setup.Result);

        Factory.Time.Advance(PastCooldown);
        await Send(setup, setup.Trigger, false);
        var runsAfterChange = Runs(setup.Result);

        Factory.Time.Advance(PastCooldown);
        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(1, runsAfterFirstValue);
        Assert.Equal(2, runsAfterChange);
        Assert.Equal(3, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task ValueChangeRunsAgainWhenConditionsAreMetAgain()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        // Act
        await Send(setup, setup.Trigger, true);
        await Send(setup, setup.Trigger, false);
        Factory.Time.Advance(PastCooldown);
        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(2, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task UnmetConditionsDoNotRunAndDoNotUseLimits()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        // Act
        await Send(setup, setup.Trigger, false);
        var runsWithUnmetConditions = Runs(setup.Result);

        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(0, runsWithUnmetConditions);
        Assert.Equal(1, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task NewTriggerDoesNotRunOnCurrentOperationValue()
    {
        // Arrange
        Factory.Time.MoveToNextUtcDay(TimeSpan.FromHours(1));

        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var trigger = await PostBooleanOperation(device);
        var result = await PostBooleanOperation(device);
        await StartBrokerClient(broker);
        var setup = new AutomationSetup(broker, Guid.Empty, trigger, result, await SubscriptionOf(trigger));

        await Send(setup, trigger, true);

        await PostAutomation(home, [], [CreateResult(result, JsonValue.Create(true))], [CreateTrigger(trigger)]);

        // Act
        await Send(setup, trigger, true);
        var runsOnCurrentValue = Runs(result);

        await Send(setup, trigger, false);

        // Assert
        Assert.Equal(0, runsOnCurrentValue);
        Assert.Equal(1, Runs(result));

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task CooldownBlocksRunAndThenAllowsIt()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        // Act
        await Send(setup, setup.Trigger, true);
        await Send(setup, setup.Trigger, false);
        await Send(setup, setup.Trigger, true);
        var runsDuringCooldown = Runs(setup.Result);

        await Send(setup, setup.Trigger, false);
        Factory.Time.Advance(PastCooldown);
        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(1, runsDuringCooldown);
        Assert.Equal(2, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task AutomationDailyLimitBlocksRuns()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        // Act
        for (var i = 0; i < 4; i++)
            await MeetConditionsAgain(setup, setup.Trigger);

        // Assert
        Assert.Equal(3, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task HomeDailyLimitCountsAllAutomations()
    {
        // Arrange
        Factory.Time.MoveToNextUtcDay(TimeSpan.FromHours(1));

        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var firstTrigger = await PostBooleanOperation(device);
        var secondTrigger = await PostBooleanOperation(device);
        var firstResult = await PostBooleanOperation(device);
        var secondResult = await PostBooleanOperation(device);

        await PostAutomation(home, [CreateCondition(firstTrigger)], [CreateResult(firstResult, JsonValue.Create(true))],
            [CreateTrigger(firstTrigger)]);
        await PostAutomation(home, [CreateCondition(secondTrigger)], [CreateResult(secondResult, JsonValue.Create(true))],
            [CreateTrigger(secondTrigger)]);
        await StartBrokerClient(broker);

        var first = new AutomationSetup(broker, Guid.Empty, firstTrigger, firstResult, await SubscriptionOf(firstTrigger));
        var second = new AutomationSetup(broker, Guid.Empty, secondTrigger, secondResult, await SubscriptionOf(secondTrigger));

        // Act
        for (var i = 0; i < 3; i++)
        {
            await MeetConditionsAgain(first, firstTrigger);
            await MeetConditionsAgain(second, secondTrigger);
        }

        // Assert
        Assert.Equal(2, Runs(secondResult));
        Assert.Equal(4, Runs(firstResult) + Runs(secondResult));

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task NextUtcDayResetsLimit()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);

        for (var i = 0; i < 4; i++)
            await MeetConditionsAgain(setup, setup.Trigger);

        var runsBeforeNewDay = Runs(setup.Result);

        // Act
        Factory.Time.MoveToNextUtcDay(TimeSpan.FromHours(1));
        await Send(setup, setup.Trigger, false);
        await Send(setup, setup.Trigger, true);

        // Assert
        Assert.Equal(3, runsBeforeNewDay);
        Assert.Equal(4, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task TwoMessagesAtOnceWithNewValueRunOnce()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);
        var consumedBefore = ConsumedTriggerEvents(setup.Trigger);
        using var scope = Factory.Services.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();

        // Act
        await Task.WhenAll(
            bus.Publish(Message(setup, true)),
            bus.Publish(Message(setup, true)));
        await WaitForTriggerEvents(setup.Trigger, consumedBefore + 2);

        // Either the atomic change of the last value or the cooldown can block the second run.

        // Assert
        Assert.Equal(1, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task TriggerRunsOnlyWhenEveryConditionIsMet()
    {
        // Arrange
        Factory.Time.MoveToNextUtcDay(TimeSpan.FromHours(1));

        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var trigger = await PostBooleanOperation(device);
        var firstCondition = await PostBooleanOperation(device);
        var secondCondition = await PostBooleanOperation(device);
        var result = await PostBooleanOperation(device);

        var automation = await PostAutomation(home,
            [CreateCondition(firstCondition), CreateCondition(secondCondition)],
            [CreateResult(result, JsonValue.Create(true))],
            [CreateTrigger(trigger)]);
        await StartBrokerClient(broker);

        var triggerSetup = new AutomationSetup(broker, automation, trigger, result, await SubscriptionOf(trigger));
        var firstSetup = triggerSetup with { Subscription = await SubscriptionOf(firstCondition) };
        var secondSetup = triggerSetup with { Subscription = await SubscriptionOf(secondCondition) };

        await Send(firstSetup, firstCondition, true);
        await Send(secondSetup, secondCondition, false);

        // Act
        await Send(triggerSetup, trigger, true);
        var runsWithOneConditionUnmet = Runs(result);

        await Send(secondSetup, secondCondition, true);
        await Send(triggerSetup, trigger, false);

        // Assert
        Assert.Equal(0, runsWithOneConditionUnmet);
        Assert.Equal(1, Runs(result));

        var valueRequests = Harness.Consumed.Select<LastOperationValuesRequest>()
            .Select(x => x.Context.Message.OperationIds)
            .Where(x => x.Contains(firstCondition))
            .ToList();
        Assert.Equal(2, valueRequests.Count);
        Assert.All(valueRequests, x => Assert.Contains(secondCondition, x));

        // Cleanup
        await StopBrokerClientInternal(broker);
    }

    [Fact]
    public async Task EnabledAutomationDoesNotRunOnValueThatChangedWhileItWasDisabled()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: false);
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        // Act
        await SetEnabled(client, setup.Automation, false);
        await Send(setup, setup.Trigger, true);
        var runsWhileDisabled = Runs(setup.Result);

        await SetEnabled(client, setup.Automation, true);
        await Send(setup, setup.Trigger, true);
        var runsOnTheSameValue = Runs(setup.Result);

        await Send(setup, setup.Trigger, false);

        // Assert
        Assert.Equal(0, runsWhileDisabled);
        Assert.Equal(0, runsOnTheSameValue);
        Assert.Equal(1, Runs(setup.Result));

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    [Fact]
    public async Task LastTriggeredAtUtcIsSetAfterRun()
    {
        // Arrange
        var setup = await SetUpAutomation(withCondition: true);
        var client = CreateClient();
        await AuthorizeClientAsUser(client);

        var before = await GetAutomation(client, setup.Automation);

        // Act
        await Send(setup, setup.Trigger, true);
        var after = await GetAutomation(client, setup.Automation);

        // Assert
        Assert.Null(before["lastTriggeredAtUtc"]);
        Assert.NotNull(after["lastTriggeredAtUtc"]);
        Assert.Equal(1, Runs(setup.Result));

        Assert.Equal(0, before["runLimits"]!["runsToday"]!.GetValue<int>());
        Assert.Equal(1, after["runLimits"]!["runsToday"]!.GetValue<int>());
        Assert.Equal(3, after["runLimits"]!["runsPerDay"]!.GetValue<int>());

        var list = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={after["homeId"]!.GetValue<Guid>()}");
        var homeLimits = JsonNode.Parse(await list.Content.ReadAsStringAsync())!["homeRunLimits"]!;
        Assert.Equal(1, homeLimits["runsToday"]!.GetValue<int>());
        Assert.Equal(4, homeLimits["runsPerDay"]!.GetValue<int>());
        Assert.Equal(30, after["runLimits"]!["cooldownSeconds"]!.GetValue<int>());
        Assert.NotNull(after["runLimits"]!["cooldownEndsAtUtc"]);

        // Cleanup
        await StopBrokerClientInternal(setup.Broker);
    }

    /// <summary>
    /// Starts at 01:00 UTC of the next day, so a test never
    /// crosses midnight and the daily counters cannot reset in the middle of it.
    /// </summary>
    private async Task<AutomationSetup> SetUpAutomation(bool withCondition)
    {
        Factory.Time.MoveToNextUtcDay(TimeSpan.FromHours(1));

        var broker = await PostMqttBroker();
        var home = await PostAndPutBrokerForHome(broker);
        var device = await PostDevice(home);
        var trigger = await PostBooleanOperation(device);
        var result = await PostBooleanOperation(device);

        List<PostConditionItemRequest> conditions = withCondition ? [CreateCondition(trigger)] : [];
        var automation = await PostAutomation(home, conditions, [CreateResult(result, JsonValue.Create(true))],
            [CreateTrigger(trigger)]);
        await StartBrokerClient(broker);

        return new AutomationSetup(broker, automation, trigger, result, await SubscriptionOf(trigger));
    }

    private async Task<Guid> SubscriptionOf(Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var devicesContext = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        var operation = await devicesContext.Operations
            .AsNoTracking()
            .FirstAsync(x => x.Id == operationId);

        return operation.DataPointId!.Value;
    }

    private async Task MeetConditionsAgain(AutomationSetup setup, Guid trigger)
    {
        await Send(setup, trigger, false);
        Factory.Time.Advance(PastCooldown);
        await Send(setup, trigger, true);
    }

    private async Task Send(AutomationSetup setup, Guid trigger, bool value)
    {
        var consumedBefore = ConsumedTriggerEvents(trigger);

        using var scope = Factory.Services.CreateScope();
        var bus = scope.ServiceProvider.GetRequiredService<IPublishMessageBus>();
        await bus.Publish(Message(setup, value));

        await WaitForTriggerEvents(trigger, consumedBefore + 1);
    }

    private Task WaitForTriggerEvents(Guid trigger, int count)
        => Wait.Until(
            () => ConsumedTriggerEvents(trigger) >= count,
            $"{count} {nameof(ProcessedOperationTriggerAutomationEvent)} for operation {trigger} to be consumed");

    private static MessageReceivedFromDeviceEvent Message(AutomationSetup setup, bool value) => new()
    {
        BrokerId = setup.Broker,
        SubscribtionId = setup.Subscription,
        Payload = value ? /*lang=json,strict*/ "{\"value\": true}" : /*lang=json,strict*/ "{\"value\": false}"
    };

    private static async Task SetEnabled(HttpClient client, Guid automationId, bool isEnabled)
    {
        var request = new JsonObject { ["isEnabled"] = isEnabled };
        var response = await client.PutAsync($"{Paths.AutomationPath}/{automationId}/state", request.Serialize());
        Assert.True(response.IsSuccessStatusCode);
    }

    private static async Task<JsonNode> GetAutomation(HttpClient client, Guid automationId)
    {
        var response = await client.GetAsync($"{Paths.AutomationPath}/{automationId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var automation = JsonNode.Parse(await response.Content.ReadAsStringAsync());
        Assert.NotNull(automation);
        return automation;
    }

    private ITestHarness Harness => Factory.Server.Services.GetRequiredService<ITestHarness>();

    private int ConsumedTriggerEvents(Guid operationId) => Harness
        .Consumed.Select<ProcessedOperationTriggerAutomationEvent>()
        .Count(x => x.Context.Message.OperationId == operationId);

    private int Runs(Guid resultOperation) => Harness
        .Published.Select<ExternalDeviceActionRequest>()
        .Count(x => x.Context.Message.OperationsWithValues.Any(o => o.OperationId == resultOperation));

    private sealed record AutomationSetup(Guid Broker, Guid Automation, Guid Trigger, Guid Result, Guid Subscription);
}
