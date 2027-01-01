namespace Senswave.Presentation.Api.EndTests.Automations;

[Trait("Collection", "EnvironmentTests")]
public class AutomationTests(EnvironmentFixture fixture, ITestOutputHelper output) : EnvironmentTest(fixture, output)
{
    [Fact]
    public async Task OwnerManagesAnAutomation()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var sourceId = await CreateBooleanOperation(deviceId);
        var targetId = await CreateBooleanOperation(deviceId);
        var name = NewName("automation");
        var newName = NewName("automation");

        // Act: create
        var automationId = await CreateAutomation(
            home.HomeId,
            [sourceId],
            [BooleanCondition(sourceId, true)],
            [OperationResult(targetId, true)],
            name: name);

        // Assert: a new automation is enabled and has not run
        var automation = await ReadAutomation(automationId);
        Assert.Equal(home.HomeId, automation["homeId"]?.GetValue<Guid>());
        Assert.Equal(name, automation["name"]?.GetValue<string>());
        Assert.True(automation["isEnabled"]?.GetValue<bool>());
        Assert.Null(automation["lastTriggeredAtUtc"]);
        Assert.Equal(0, automation["runLimits"]?["runsToday"]?.GetValue<int>());

        var trigger = Assert.Single(automation["triggers"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(sourceId, trigger["operationId"]?.GetValue<Guid>());
        Assert.Equal("Operation", trigger["type"]?.GetValue<string>());

        var condition = Assert.Single(automation["conditions"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(sourceId, condition["operationId"]?.GetValue<Guid>());
        Assert.Equal("Boolean", condition["type"]?.GetValue<string>());
        Assert.True(condition["configuration"]?["value"]?.GetValue<bool>());

        var result = Assert.Single(automation["results"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(targetId, result["operationId"]?.GetValue<Guid>());
        Assert.True(result["configuration"]?["value"]?.GetValue<bool>());

        // Act: list the automations of the home
        var list = await ReadJson($"{Paths.AutomationPath}/display?homeId={home.HomeId}");

        // Assert
        Assert.Contains(list["items"]!.AsArray().OfType<JsonObject>(), item => item["id"]?.GetValue<Guid>() == automationId);
        Assert.Equal(0, list["homeRunLimits"]?["runsToday"]?.GetValue<int>());

        // Act: rename
        using var patch = await Owner.PatchAsync(
            $"{Paths.AutomationPath}/{automationId}",
            Json(new JsonObject { ["name"] = newName }));

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, patch);
        Assert.Equal(newName, (await ReadAutomation(automationId))["name"]?.GetValue<string>());

        // Act and assert: disable, then enable
        await SetAutomationState(automationId, false);
        Assert.False((await ReadAutomation(automationId))["isEnabled"]?.GetValue<bool>());

        await SetAutomationState(automationId, true);
        Assert.True((await ReadAutomation(automationId))["isEnabled"]?.GetValue<bool>());

        // Act: delete
        using var delete = await Owner.DeleteAsync($"{Paths.AutomationPath}/{automationId}");
        using var deleteAgain = await Owner.DeleteAsync($"{Paths.AutomationPath}/{automationId}");

        // Assert: the second delete finds nothing
        await Assert.Status(HttpStatusCode.NoContent, delete);
        await Assert.Status(HttpStatusCode.NotFound, deleteAgain);
    }

    [Fact]
    public async Task OwnerAddsAndRemovesTriggersConditionsAndResults()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var operationA = await CreateBooleanOperation(deviceId);
        var operationB = await CreateBooleanOperation(deviceId);
        var operationC = await CreateBooleanOperation(deviceId);
        var automationId = await CreateAutomation(home.HomeId, [operationA], [], [OperationResult(operationC, true)]);

        // Act: add one of each
        using var putTrigger = await Owner.PutAsync(
            $"{Paths.AutomationTriggersPath}/{automationId}", Json(OperationTrigger(operationB)));
        using var putCondition = await Owner.PutAsync(
            $"{Paths.AutomationConditionsPath}/{automationId}", Json(BooleanCondition(operationA, true)));
        using var putResult = await Owner.PutAsync(
            $"{Paths.AutomationResultsPath}/{automationId}", Json(OperationResult(operationB, true)));

        // Assert: the calls return no id, so the ids come from the automation
        await Assert.Status(HttpStatusCode.OK, putTrigger);
        await Assert.Status(HttpStatusCode.OK, putCondition);
        await Assert.Status(HttpStatusCode.OK, putResult);

        var automation = await ReadAutomation(automationId);
        Assert.Equal(2, automation["triggers"]!.AsArray().Count);
        var condition = Assert.Single(automation["conditions"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(2, automation["results"]!.AsArray().Count);

        var triggerId = IdOfOperation(automation, "triggers", operationB);
        var conditionId = condition["id"]!.GetValue<Guid>();
        var resultId = IdOfOperation(automation, "results", operationB);

        // Act: remove what was added
        using var deleteTrigger = await Owner.DeleteAsync($"{Paths.AutomationTriggersPath}/{triggerId}");
        using var deleteCondition = await Owner.DeleteAsync($"{Paths.AutomationConditionsPath}/{conditionId}");
        using var deleteResult = await Owner.DeleteAsync($"{Paths.AutomationResultsPath}/{resultId}");

        // Assert
        await Assert.Status(HttpStatusCode.NoContent, deleteTrigger);
        await Assert.Status(HttpStatusCode.NoContent, deleteCondition);
        await Assert.Status(HttpStatusCode.NoContent, deleteResult);

        var remaining = await ReadAutomation(automationId);
        Assert.Single(remaining["triggers"]!.AsArray());
        Assert.Empty(remaining["conditions"]!.AsArray());
        Assert.Single(remaining["results"]!.AsArray());
    }

    [Fact]
    public async Task DeletingAnOperation_AsksForAReview()
    {
        // Arrange
        var home = await CreateDeviceHome();
        var deviceId = await CreateDevice(home);
        var deletedId = await CreateBooleanOperation(deviceId);
        var keptId = await CreateBooleanOperation(deviceId);
        var operation = await ReadJson($"{Paths.OperationsPath}/{deletedId}");
        var automationId = await CreateAutomation(
            home.HomeId,
            [deletedId, keptId],
            [BooleanCondition(deletedId, true)],
            [OperationResult(keptId, true)]);

        // Act
        using var delete = await Owner.DeleteAsync($"{Paths.OperationsPath}/{deletedId}");

        // Assert: the automation is disabled, keeps its other parts and names the operation
        await Assert.Status(HttpStatusCode.NoContent, delete);
        var automation = await ReadAutomation(automationId);
        Assert.False(automation["isEnabled"]?.GetValue<bool>());
        Assert.True(automation["review"]?["requiresReview"]?.GetValue<bool>());
        Assert.Contains(operation["name"]!.GetValue<string>(), automation["review"]!["description"]!.GetValue<string>(), StringComparison.Ordinal);

        var trigger = Assert.Single(automation["triggers"]!.AsArray().OfType<JsonObject>());
        Assert.Equal(keptId, trigger["operationId"]?.GetValue<Guid>());
        Assert.Empty(automation["conditions"]!.AsArray());
        Assert.Single(automation["results"]!.AsArray());

        // Act: enable it again
        await SetAutomationState(automationId, true);

        // Assert
        var enabled = await ReadAutomation(automationId);
        Assert.True(enabled["isEnabled"]?.GetValue<bool>());
        Assert.False(enabled["review"]?["requiresReview"]?.GetValue<bool>());
    }

    // The API does not order the items, so the test finds one by its operation.
    private static Guid IdOfOperation(JsonObject automation, string items, Guid operationId) =>
        automation[items]!.AsArray().OfType<JsonObject>()
            .Single(item => item["operationId"]?.GetValue<Guid>() == operationId)["id"]!.GetValue<Guid>();
}
