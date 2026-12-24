using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;

namespace Senswave.EndTests.Automations;

[Trait("Collection", "EndTest")]
public class AutomationsNoAccessTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingAutomation()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var entities = await SetUpTestEntities();
        var operationId = entities.OperationId2;

        Func<Guid, Task<HttpResponseMessage>>[] requests =
        [
            id => stranger.GetAsync($"{Paths.AutomationPath}/{id}"),
            id => stranger.PatchAsync($"{Paths.AutomationPath}/{id}", new JsonObject { ["name"] = "Stranger" }.Serialize()),
            id => stranger.PutAsync($"{Paths.AutomationPath}/{id}/state", new JsonObject { ["isEnabled"] = false }.Serialize()),
            id => stranger.DeleteAsync($"{Paths.AutomationPath}/{id}"),
            id => stranger.PutAsync($"{Paths.AutomationTriggersPath}/{id}", CreateTrigger(operationId).Serialize()),
            id => stranger.PutAsync($"{Paths.AutomationConditionsPath}/{id}", CreateCondition(operationId).Serialize()),
            id => stranger.PutAsync($"{Paths.AutomationResultsPath}/{id}", CreateResult(operationId, JsonValue.Create(1)).Serialize())
        ];

        foreach (var request in requests)
        {
            // Act
            var foreign = await request(entities.AutomationId);
            var missing = await request(Guid.NewGuid());

            // Assert
            await NoAccessAssertions.AssertSameNotFound(missing, foreign);
        }
    }

    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingPartOfAnAutomation()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var entities = await SetUpTestEntities();

        using var scope = Factory.Services.CreateScope();
        var automation = await scope.ServiceProvider.GetRequiredService<AutomationsContext>().Automations
            .Include(x => x.Triggers)
            .Include(x => x.Conditions)
            .Include(x => x.Results)
            .FirstAsync(x => x.Id == entities.AutomationId);

        (string Path, Guid Id)[] parts =
        [
            (Paths.AutomationTriggersPath, automation.Triggers.First().Id),
            (Paths.AutomationConditionsPath, automation.Conditions.First().Id),
            (Paths.AutomationResultsPath, automation.Results.First().Id)
        ];

        foreach (var (path, id) in parts)
        {
            // Act
            var foreign = await stranger.DeleteAsync($"{path}/{id}");
            var missing = await stranger.DeleteAsync($"{path}/{Guid.NewGuid()}");

            // Assert
            await NoAccessAssertions.AssertSameNotFound(missing, foreign);
        }
    }

    [Fact]
    public async Task StrangerGetsTheSameAnswerAsForAMissingHome()
    {
        // Arrange
        var stranger = await CreateIntruder();
        var entities = await SetUpTestEntities();

        // Act
        var foreignCreate = await stranger.PostAsync(Paths.AutomationPath, NewAutomation(entities.HomeId, entities).Serialize());
        var missingCreate = await stranger.PostAsync(Paths.AutomationPath, NewAutomation(Guid.NewGuid(), entities).Serialize());
        var foreignList = await stranger.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");
        var missingList = await stranger.GetAsync($"{Paths.AutomationPath}/display?homeId={Guid.NewGuid()}");

        // Assert
        await NoAccessAssertions.AssertSameNotFound(missingCreate, foreignCreate);
        await NoAccessAssertions.AssertSameNotFound(missingList, foreignList);
    }

    private static CreateAutomationRequest NewAutomation(Guid homeId, BaseUserEntities entities) => new()
    {
        HomeId = homeId,
        Name = Guid.NewGuid().ToString()[1..30],
        Icon = "gear",
        Triggers = [CreateTrigger(entities.OperationId1)],
        Conditions = [CreateCondition(entities.OperationId1)],
        Results = [CreateResult(entities.OperationId2, JsonValue.Create(1))]
    };
}
