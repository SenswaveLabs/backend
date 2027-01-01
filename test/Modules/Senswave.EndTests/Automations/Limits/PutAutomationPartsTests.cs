using Senswave.TestInfrastructure.TestEnvironments.Limit;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;

namespace Senswave.EndTests.Automations.Limits;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class PutAutomationPartsTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    [Fact]
    public async Task PartOverTheLimitIsRejected()
    {
        // Arrange
        await CleanAutomations();
        var client = CreateClient();
        var homeId = await PostHomeWithBroker();
        var device = await PostDevice(homeId);
        var first = await PostBooleanOperation(device);
        var second = await PostBooleanOperation(device);
        var third = await PostBooleanOperation(device);
        await AuthorizeClientAsUser(client);
        var automationId = await client.PostAutomation(homeId, [CreateCondition(first)], [CreateResult(first)]);

        (string Path, Func<Guid, object> Part, string Code)[] parts =
        [
            (Paths.AutomationTriggersPath, id => new PostTriggerItemRequest { OperationId = id }, "TriggersLimitReached"),
            (Paths.AutomationConditionsPath, id => CreateCondition(id), "ConditionsLimitReached"),
            (Paths.AutomationResultsPath, id => CreateResult(id), "ResultsLimitReached")
        ];

        foreach (var (path, part, code) in parts)
        {
            // Act
            var atLimit = await client.PutAsync($"{path}/{automationId}", part(second).Serialize());
            var overLimit = await client.PutAsync($"{path}/{automationId}", part(third).Serialize());

            // Assert
            Assert.Equal(HttpStatusCode.OK, atLimit.StatusCode);
            await AutomationAssertions.AssertError(overLimit, HttpStatusCode.Conflict, code);
        }
    }
}
