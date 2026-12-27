using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Infrastructure;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.Automations.TriggerOperationEvent;
using Senswave.Integration.DataTransfer.MessageOperationProcessed;
using Senswave.Integration.DataTransfer.MessageReceivedFromDevice;
using Senswave.Integration.DataTransfer.PublishMessageToDevice;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

// The API refuses such operations, so the tests store them directly, as older versions did.
[Trait("Collection", "EndTest")]
public class StoredOperationOfOtherHomeTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task ResultInTheSameHomeIsSentToTheDevice()
    {
        // Arrange
        var home = await SetUpTestEntities();

        // Act
        await FireTrigger(home);

        // Assert
        await WaitForResult(home.OperationId2);
        Assert.True(await IsSentToDevice(home.OperationId2));
    }

    [Fact]
    public async Task ResultInAnotherHomeIsNotSentToTheDevice()
    {
        // Arrange
        var home = await SetUpTestEntities();
        var otherHome = await SetUpTestEntities();
        await ChangeAutomation(home.AutomationId, x => x.Results.Single().OperationId = otherHome.OperationId2);

        // Act
        await FireTrigger(home);

        // Assert
        await WaitForResult(otherHome.OperationId2);
        Assert.False(await IsSentToDevice(otherHome.OperationId2));
    }

    [Fact]
    public async Task ConditionInAnotherHomeStopsTheRun()
    {
        // Arrange
        var home = await SetUpTestEntities();
        var otherHome = await SetUpTestEntities();
        await SetOperationValue(otherHome.OperationId1, JsonValue.Create(true));
        await ChangeAutomation(home.AutomationId, x => x.Conditions.Single().OperationId = otherHome.OperationId1);

        // Act
        await FireTrigger(home);

        // Assert
        Assert.DoesNotContain(
            Harness.Published.Select<ExternalDeviceActionRequest>(),
            x => HasResult(x.Context.Message, home.OperationId2));
    }

    private ITestHarness Harness => Services.GetRequiredService<ITestHarness>();

    private static bool HasResult(ExternalDeviceActionRequest message, Guid operationId)
        => message.OperationsWithValues.Any(x => x.OperationId == operationId);

    private async Task ChangeAutomation(Guid automationId, Action<Automation> change)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        var automation = await context.Automations
            .Include(x => x.Conditions)
            .Include(x => x.Results)
            .SingleAsync(x => x.Id == automationId);

        change(automation);
        await context.SaveChangesAsync();
    }

    private async Task FireTrigger(BaseUserEntities home)
    {
        using var scope = Services.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IPublishMessageBus>().Publish(new MessageReceivedFromDeviceEvent
        {
            BrokerId = home.BrokerId,
            SubscribtionId = await GetSubscription(home.OperationId1),
            Payload = /*lang=json,strict*/ "{\"value\": true}"
        });

        await Wait.Until(
            () => Harness.Consumed.Select<ProcessedOperationTriggerAutomationEvent>()
                .Any(x => x.Context.Message.OperationId == home.OperationId1),
            "the trigger event to be consumed");
    }

    private Task WaitForResult(Guid operationId) => Wait.Until(
        () => Harness.Consumed.Select<ExternalDeviceActionRequest>().Any(x => HasResult(x.Context.Message, operationId)),
        "the results of the automation to be consumed");

    private async Task<bool> IsSentToDevice(Guid operationId)
    {
        var subscriptionId = await GetSubscription(operationId);

        return Harness.Published.Select<PublishMessageToDeviceRequest>()
            .Any(x => x.Context.Message.DataSourceReferenceId == subscriptionId);
    }

    private async Task<Guid> GetSubscription(Guid operationId)
    {
        using var scope = Services.CreateScope();

        return await scope.ServiceProvider.GetRequiredService<DevicesContext>().Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataReference!.DataSourceDataReferenceId)
            .SingleAsync();
    }
}
