namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Helpers for automations. The API does not delete the automations of a home together with the
/// home, so each of them has its own entry in <see cref="Tracker"/>.
/// </summary>
public abstract partial class EnvironmentTest
{
    private const string AutomationIcon = "gear";

    // An automation: 404, because the account no longer has it.
    private static readonly HttpStatusCode[] AutomationGone = [HttpStatusCode.NotFound];

    /// <summary>
    /// Creates an automation in the home with a trigger on each of the operations, and registers its
    /// delete in <see cref="Tracker"/>. Create it after its home, so the tracker deletes it first.
    /// The client is the owner unless the caller says otherwise.
    /// </summary>
    protected async Task<Guid> CreateAutomation(
        Guid homeId,
        IEnumerable<Guid> triggerOperationIds,
        JsonArray conditions,
        JsonArray results,
        HttpClient? client = null,
        string? name = null)
    {
        var creator = client ?? Owner;
        var triggers = new JsonArray();
        foreach (var operationId in triggerOperationIds)
            triggers.Add(OperationTrigger(operationId));

        using var response = await creator.PostAsync(Paths.AutomationPath, Json(new JsonObject
        {
            ["homeId"] = homeId,
            ["name"] = name ?? NewName("automation"),
            ["icon"] = AutomationIcon,
            ["triggers"] = triggers,
            ["conditions"] = conditions,
            ["results"] = results,
        }));

        var created = await Assert.StatusAndBody<JsonObject>(HttpStatusCode.Created, response);
        var automationId = created["id"]!.GetValue<Guid>();

        Tracker.Add($"automation {automationId}", () => DeleteIfPresent(Owner, $"{Paths.AutomationPath}/{automationId}", AutomationGone));
        return automationId;
    }

    /// <summary>
    /// A condition that holds while the last value of the boolean operation is <paramref name="value"/>.
    /// </summary>
    protected static JsonObject BooleanCondition(Guid operationId, bool value) => new()
    {
        ["operationId"] = operationId,
        ["type"] = "Boolean",
        ["configuration"] = new JsonObject { ["value"] = value },
    };

    /// <summary>
    /// A result that sends <paramref name="value"/> to the operation.
    /// </summary>
    protected static JsonObject OperationResult(Guid operationId, JsonNode value) => new()
    {
        ["type"] = "Operation",
        ["operationId"] = operationId,
        ["configuration"] = new JsonObject { ["value"] = value },
    };

    /// <summary>
    /// A trigger that fires when the value of the operation changes.
    /// </summary>
    protected static JsonObject OperationTrigger(Guid operationId) => new()
    {
        ["type"] = "Operation",
        ["operationId"] = operationId,
        ["configuration"] = new JsonObject(),
    };

    /// <summary>
    /// The owner reads the automation.
    /// </summary>
    protected Task<JsonObject> ReadAutomation(Guid automationId) =>
        ReadJson($"{Paths.AutomationPath}/{automationId}");

    /// <summary>
    /// The owner enables or disables the automation; the API answers 204.
    /// </summary>
    protected async Task SetAutomationState(Guid automationId, bool isEnabled)
    {
        using var response = await Owner.PutAsync(
            $"{Paths.AutomationPath}/{automationId}/state",
            Json(new JsonObject { ["isEnabled"] = isEnabled }));

        await Assert.Status(HttpStatusCode.NoContent, response);
    }
}
