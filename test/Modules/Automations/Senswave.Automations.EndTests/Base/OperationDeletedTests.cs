using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.Automations.EndTests.Base;

[Trait("Collection", "EndTest")]
public class OperationDeletedTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly TimeSpan ReviewTimeout = TimeSpan.FromSeconds(15);

    [Fact]
    public async Task ListAndDetailsMarkMissingOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var delete = await client.DeleteAsync($"{Paths.OperationsPathV2}/{entities.OperationId1}");
        var list = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");
        var details = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);

        var listJson = JsonNode.Parse(await list.Content.ReadAsStringAsync())!;
        var fromList = listJson["items"]!.AsArray().Single(x => x!["id"]!.GetValue<Guid>() == entities.AutomationId)!;
        AssertConditionMissing(fromList);

        var detailsJson = JsonNode.Parse(await details.Content.ReadAsStringAsync())!;
        AssertConditionMissing(detailsJson);
        Assert.False(detailsJson["results"]![0]!["operationMissing"]!.GetValue<bool>());
        Assert.NotEmpty(detailsJson["results"]![0]!["operationName"]!.GetValue<string>());
    }

    [Fact]
    public async Task DeletingOperationsDisablesAutomationAndExtendsReview()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var conditionName = await GetOperationName(client, entities.OperationId1);
        var resultName = await GetOperationName(client, entities.OperationId2);

        // Act
        await client.DeleteAsync($"{Paths.OperationsPathV2}/{entities.OperationId1}");
        await WaitForReview(entities.AutomationId, $"Deleted operations: {conditionName}.");
        await client.DeleteAsync($"{Paths.OperationsPathV2}/{entities.OperationId2}");
        await WaitForReview(entities.AutomationId, $"Deleted operations: {conditionName}, {resultName}.");
        var details = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        var json = JsonNode.Parse(await details.Content.ReadAsStringAsync())!;
        Assert.False(json["isEnabled"]!.GetValue<bool>());
        Assert.True(json["review"]!["requiresReview"]!.GetValue<bool>());
        Assert.Equal("OperationDeleted", json["review"]!["type"]!.GetValue<string>());
        Assert.Equal($"Deleted operations: {conditionName}, {resultName}.", json["review"]!["description"]!.GetValue<string>());
        Assert.Single(json["conditions"]!.AsArray());
        Assert.Single(json["results"]!.AsArray());
        Assert.True(json["results"]![0]!["operationMissing"]!.GetValue<bool>());
    }

    [Fact]
    public async Task EnablingFailsUntilBrokenConditionIsDeleted()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        await client.DeleteAsync($"{Paths.OperationsPathV2}/{entities.OperationId1}");
        await WaitForReviewType(entities.AutomationId, AutomationReviewType.OperationDeleted);
        var conditionId = await GetConditionId(entities.AutomationId);

        // Act
        var blocked = await client.PutAsync($"{Paths.AutomationPath}/{entities.AutomationId}/state", StateRequest(true).Serialize());
        var deleteCondition = await client.DeleteAsync($"{Paths.AutomationConditionsPath}/{conditionId}");
        var enabled = await client.PutAsync($"{Paths.AutomationPath}/{entities.AutomationId}/state", StateRequest(true).Serialize());
        var details = await client.GetAsync($"{Paths.AutomationPath}/{entities.AutomationId}");

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Contains("AutomationHasMissingOperations", await blocked.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NoContent, deleteCondition.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, enabled.StatusCode);

        var json = JsonNode.Parse(await details.Content.ReadAsStringAsync())!;
        Assert.True(json["isEnabled"]!.GetValue<bool>());
        Assert.False(json["review"]!["requiresReview"]!.GetValue<bool>());
        Assert.Equal("None", json["review"]!["type"]!.GetValue<string>());
        Assert.Equal(string.Empty, json["review"]!["description"]!.GetValue<string>());
    }

    private static void AssertConditionMissing(JsonNode automation)
    {
        var condition = automation["conditions"]![0]!;
        Assert.True(condition["operationMissing"]!.GetValue<bool>());
        Assert.Equal(string.Empty, condition["operationName"]!.GetValue<string>());
    }

    private static async Task<string> GetOperationName(HttpClient client, Guid operationId)
    {
        var response = await client.GetAsync($"{Paths.OperationsPath}/{operationId}");
        var json = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        return json["name"]!.GetValue<string>();
    }

    private async Task<Guid> GetConditionId(Guid automationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
        return await context.AutomationConditions
            .Where(x => x.Automation.Id == automationId)
            .Select(x => x.Id)
            .FirstAsync();
    }

    private Task WaitForReviewType(Guid automationId, AutomationReviewType type)
        => WaitUntil(automationId, x => x.ReviewType == type);

    private Task WaitForReview(Guid automationId, string description)
        => WaitUntil(automationId, x => x.ReviewDescription == description);

    private async Task WaitUntil(Guid automationId, Func<Domain.Entities.Automation, bool> condition)
    {
        var deadline = DateTime.UtcNow + ReviewTimeout;

        while (DateTime.UtcNow < deadline)
        {
            using var scope = Factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();
            var automation = await context.Automations.AsNoTracking().FirstAsync(x => x.Id == automationId);

            if (condition(automation))
                return;

            await Task.Delay(TimeSpan.FromMilliseconds(200));
        }

        Assert.Fail("The automation review was not set in time.");
    }

    private static JsonObject StateRequest(bool isEnabled) => new()
    {
        ["isEnabled"] = isEnabled
    };
}
