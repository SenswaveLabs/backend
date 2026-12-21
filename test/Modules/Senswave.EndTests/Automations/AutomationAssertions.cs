using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

internal static class AutomationAssertions
{
    public static async Task<JsonObject> GetAutomation(HttpClient client, Guid automationId)
    {
        var response = await client.GetAsync($"{Paths.AutomationPath}/{automationId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
    }

    public static async Task<JsonArray> GetTriggers(HttpClient client, Guid automationId)
        => (await GetAutomation(client, automationId))["triggers"]!.AsArray();

    public static async Task<Guid> GetFirstTriggerId(HttpClient client, Guid automationId)
        => (await GetTriggers(client, automationId))[0]!["id"]!.GetValue<Guid>();

    public static void AssertOperationTrigger(JsonNode trigger, Guid operationId)
    {
        Assert.NotEqual(Guid.Empty, trigger["id"]!.GetValue<Guid>());
        Assert.Equal("Operation", trigger["type"]!.GetValue<string>());
        Assert.Equal(operationId, trigger["operationId"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(trigger["operationName"]!.GetValue<string>()));
        Assert.NotNull(trigger["configuration"]);
        Assert.False(trigger.AsObject().ContainsKey("lastValue"));
    }

    public static void AssertNewAutomationContract(JsonObject automation, Guid triggerOperationId)
    {
        var trigger = Assert.Single(automation["triggers"]!.AsArray())!;
        AssertOperationTrigger(trigger, triggerOperationId);
        Assert.False(automation.ContainsKey("conditionConnector"));
        Assert.True(automation.ContainsKey("lastTriggeredAtUtc"));
        Assert.Null(automation["lastTriggeredAtUtc"]);

        var limits = automation["runLimits"]!;
        Assert.Null(limits["cooldownEndsAtUtc"]);
        Assert.Equal(0, limits["runsToday"]!.GetValue<int>());
        Assert.True(limits["cooldownSeconds"]!.GetValue<int>() > 0);
        Assert.True(limits["runsPerDay"]!.GetValue<int>() > 0);
        Assert.False(limits.AsObject().ContainsKey("homeRunsToday"));
    }

    public static async Task AssertError(HttpResponseMessage response, HttpStatusCode statusCode, string code)
    {
        Assert.Equal(statusCode, response.StatusCode);

        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());

        Assert.Contains(code, codes);
    }
}
