using Senswave.LiveUpdates.Api.Events.Automations;
using Senswave.LiveUpdates.EndTests.Extensions;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestEnvironments.Common;

namespace Senswave.LiveUpdates.EndTests.Automations;

/// <summary>
/// AutomationRequiresReviewEvent delivered to the home owner only.
/// </summary>
[Collection(GlobalUsings.LiveUpdatesCollection)]
[Trait("Collection", "EndTest")]
public class AutomationLiveEventsTests(BaseTestEnvironment factory) : BaseLiveEventsTest(factory)
{
    [Fact]
    public async Task DeletingOperationSendsAutomationRequiresReviewToOwnerOnly()
    {
        // Arrange
        var entities = await SetUpTestEntities();
        var (client, _, ownerUpdates) = await Connect();
        var (_, _, friendUpdates) = await Connect(asFriend: true);

        // Act
        var response = await client.DeleteAsync($"{Paths.OperationsPathV2}/{entities.OperationId1}");

        // Assert
        Assert.True(response.IsSuccessStatusCode);
        var payload = await ownerUpdates.WaitFor(AutomationsLiveEventNames.AutomationRequiresReview,
            p => p.Has("automationId", entities.AutomationId));
        Assert.True(payload.Has("homeId", entities.HomeId));
        Assert.True(payload.Has("reviewType", "OperationDeleted"));
        Assert.NotNull(payload["eventId"]);
        Assert.NotNull(payload["occurredAtUtc"]);
        LiveUpdatesRecorder.AssertHasNoRoutingMetadata(payload);
        await friendUpdates.AssertNotReceived(AutomationsLiveEventNames.AutomationRequiresReview,
            p => p.Has("automationId", entities.AutomationId));
    }
}
