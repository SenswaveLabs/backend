using System.Text.Json.Nodes;

namespace Senswave.EndTests.Automations;

/// <summary>Reads automations through the API and checks error codes for the automation tests.</summary>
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

    /// <summary>Checks the trigger fields of the API contract.</summary>
    public static void AssertOperationTrigger(JsonNode trigger, Guid operationId)
    {
        Assert.NotEqual(Guid.Empty, trigger["id"]!.GetValue<Guid>());
        Assert.Equal("Operation", trigger["type"]!.GetValue<string>());
        Assert.Equal(operationId, trigger["operationId"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(trigger["operationName"]!.GetValue<string>()));
        Assert.NotNull(trigger["configuration"]);
        Assert.False(trigger.AsObject().ContainsKey("lastValue"));
    }

    /// <summary>Checks the fields that triggers added and removed from an automation.</summary>
    public static void AssertNewAutomationContract(JsonObject automation, Guid triggerOperationId)
    {
        var trigger = Assert.Single(automation["triggers"]!.AsArray())!;
        AssertOperationTrigger(trigger, triggerOperationId);
        Assert.False(automation.ContainsKey("conditionConnector"));
        Assert.True(automation.ContainsKey("lastTriggeredAtUtc"));
        Assert.Null(automation["lastTriggeredAtUtc"]);
    }

    public static async Task AssertError(HttpResponseMessage response, HttpStatusCode statusCode, string code)
    {
        Assert.Equal(statusCode, response.StatusCode);

        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());

        Assert.Contains(code, codes);
    }
}
