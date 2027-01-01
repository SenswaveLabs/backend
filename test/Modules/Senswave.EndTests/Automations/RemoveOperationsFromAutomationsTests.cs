using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Integration.Automations.Events;
using Senswave.Integration.Automations.RemoveOperations;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class RemoveOperationsFromAutomationsTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task RemovesThePartsAndAsksForAReviewUntilTheAutomationIsEnabled()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var (deleted, kept) = (entities.OperationId1, entities.OperationId2);
        var automationId = await PostAutomation(
            entities.HomeId,
            [CreateCondition(deleted), CreateCondition(kept, "Number", new JsonObject { ["min"] = 1, ["max"] = 2 })],
            [CreateResult(deleted), CreateResult(kept, JsonValue.Create(1))],
            [CreateTrigger(deleted), CreateTrigger(kept)]);

        // Act
        var response = await RemoveOperations(new() { [deleted] = "Temperature" });

        // Assert
        Assert.True(response.IsSuccess);

        var automation = await AutomationAssertions.GetAutomation(client, automationId);
        Assert.False(automation["isEnabled"]!.GetValue<bool>());
        AssertReview(automation, true, "OperationDeleted", "Deleted operations: Temperature.");

        foreach (var parts in new[] { "triggers", "conditions", "results" })
            Assert.Equal(kept, Assert.Single(automation[parts]!.AsArray())!["operationId"]!.GetValue<Guid>());

        var display = await client.GetStringAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");
        var listed = JsonNode.Parse(display)!["items"]!.AsArray().Single(x => x!["id"]!.GetValue<Guid>() == automationId)!;
        AssertReview(listed, true, "OperationDeleted", "Deleted operations: Temperature.");

        var enabled = await client.PutAsync(
            $"{Paths.AutomationPath}/{automationId}/state", new JsonObject { ["isEnabled"] = true }.Serialize());
        Assert.Equal(HttpStatusCode.NoContent, enabled.StatusCode);

        automation = await AutomationAssertions.GetAutomation(client, automationId);
        Assert.True(automation["isEnabled"]!.GetValue<bool>());
        AssertReview(automation, false, "None", string.Empty);
    }

    [Fact]
    public async Task ChangesEveryAutomationThatUsesOneOfTheOperationsAndNoOther()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var (first, second) = (entities.OperationId1, entities.OperationId2);
        var other = await PostBooleanOperation(entities.DeviceId);

        var usedByTrigger = await PostAutomation(entities.HomeId, [], [CreateResult(other)], [CreateTrigger(second)]);
        var usedByCondition = await PostAutomation(entities.HomeId, [CreateCondition(first)], [CreateResult(other)], [CreateTrigger(other)]);
        var notUsed = await PostAutomation(entities.HomeId, [CreateCondition(other)], [CreateResult(other)]);

        // Act
        var response = await RemoveOperations(new() { [first] = "Temperature", [second] = "Motion" });

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal("Deleted operations: Motion.", await Description(client, usedByTrigger));
        Assert.Equal("Deleted operations: Temperature.", await Description(client, usedByCondition));
        Assert.Equal("Deleted operations: Temperature, Motion.", await Description(client, entities.AutomationId));

        var untouched = await AutomationAssertions.GetAutomation(client, notUsed);
        Assert.True(untouched["isEnabled"]!.GetValue<bool>());
        AssertReview(untouched, false, "None", string.Empty);

        foreach (var changed in new[] { usedByTrigger, usedByCondition, entities.AutomationId })
            Assert.Single(ReviewEvents(changed));

        Assert.Empty(ReviewEvents(notUsed));
    }

    [Fact]
    public async Task RepeatedRequestSucceedsAndChangesNothing()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var request = new Dictionary<Guid, string> { [entities.OperationId1] = "Temperature" };
        await RemoveOperations(request);

        // Act
        var response = await RemoveOperations(request);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal("Deleted operations: Temperature.", await Description(client, entities.AutomationId));

        Assert.Equal(entities.HomeId, Assert.Single(ReviewEvents(entities.AutomationId)).Context.Message.HomeId);
    }

    private IEnumerable<IPublishedMessage<AutomationReviewRequiredEvent>> ReviewEvents(Guid automationId)
        => Factory.Services.GetRequiredService<ITestHarness>().Published
            .Select<AutomationReviewRequiredEvent>(x => x.Context.Message.AutomationId == automationId);

    private async Task<RemoveOperationsFromAutomationsResponse> RemoveOperations(Dictionary<Guid, string> operations)
    {
        using var scope = Factory.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<IRequestClient<RemoveOperationsFromAutomationsRequest>>();
        var response = await client.GetResponse<RemoveOperationsFromAutomationsResponse>(
            new RemoveOperationsFromAutomationsRequest { OperationIdToName = operations });

        return response.Message;
    }

    private static async Task<string> Description(HttpClient client, Guid automationId)
        => (await AutomationAssertions.GetAutomation(client, automationId))["review"]!["description"]!.GetValue<string>();

    private static void AssertReview(JsonNode automation, bool requiresReview, string type, string description)
    {
        var review = automation["review"]!;
        Assert.Equal(requiresReview, review["requiresReview"]!.GetValue<bool>());
        Assert.Equal(type, review["type"]!.GetValue<string>());
        Assert.Equal(description, review["description"]!.GetValue<string>());
    }
}
