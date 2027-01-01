using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.LiveUpdates.Api.Events.Automations;
using Senswave.TestInfrastructure.LiveUpdates;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.LiveUpdates.Automations;

[Collection(LiveUpdatesTestDefaults.Collection)]
[Trait("Collection", "EndTest")]
public class AutomationReviewLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task RemovingAnOperationTellsOwnerAndFriendThatTheAutomationRequiresReview()
    {
        // Arrange
        var entities = await SetUpTestEntities();
        await PrepareHomeSharingForAdmin(entities.HomeId, DisplayPrivilege);
        var (_, _, ownerUpdates) = await Connect(homeId: entities.HomeId);
        var (_, _, friendUpdates) = await Connect(asFriend: true, homeId: entities.HomeId);

        // Act
        using var scope = Factory.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<IRequestClient<RemoveOperationsFromAutomationsRequest>>();
        await client.GetResponse<RemoveOperationsFromAutomationsResponse>(
            new RemoveOperationsFromAutomationsRequest { OperationIdToName = new() { [entities.OperationId1] = "Temperature" } });

        // Assert
        foreach (var updates in new[] { ownerUpdates, friendUpdates })
        {
            var payload = await updates.WaitFor(
                AutomationsLiveEventNames.AutomationRequiresReview, p => p.Has("automationId", entities.AutomationId));

            Assert.True(payload.Has("homeId", entities.HomeId));
            Assert.NotNull(payload["eventId"]);
            Assert.NotNull(payload["occurredAtUtc"]);
            LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
        }
    }
}
