using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Automations.Api.Features.PutConditionToAutomation;
using Senswave.Automations.Api.Features.PutResultToAutomation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Infrastructure;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using Senswave.TestInfrastructure.TestSetup.Models.Automations;
using System.Text.Json.Nodes;

namespace Senswave.Automations.EndTests.Base;

[Trait("Collection", "EndTest")]
public class TypedValueTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private const string ValueNotAcceptedByOperation = "ValueNotAcceptedByOperation";
    private const string ConditionNotSupportedForOperation = "ConditionNotSupportedForOperation";
    private const string InvalidConditionConfiguration = "InvalidConditionConfiguration";

    [Fact]
    public async Task BooleanResultStoresJsonBoolean()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostBoolean(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create(true));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await StoredResult(entities.AutomationId, operation);
        Assert.Equal(JsonValueKind.True, stored.Configuration["value"]!.GetValueKind());
    }

    [Fact]
    public async Task BooleanResultRejectsText()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostBoolean(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create("true"));

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task IntegerResultStoresJsonNumber()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create(50));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await StoredResult(entities.AutomationId, operation);
        Assert.Equal(JsonValueKind.Number, stored.Configuration["value"]!.GetValueKind());
        Assert.Equal(50, stored.Configuration["value"]!.GetValue<int>());
    }

    [Fact]
    public async Task IntegerResultRejectsValueOutOfRange()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create(500));

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task OptionsResultAcceptsKnownOption()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostOptions(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create("Eco"));

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await StoredResult(entities.AutomationId, operation);
        Assert.Equal("Eco", stored.Configuration["value"]!.GetValue<string>());
    }

    [Fact]
    public async Task OptionsResultRejectsUnknownOption()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostOptions(entities.DeviceId);

        // Act
        var response = await PutResult(client, entities.AutomationId, operation, JsonValue.Create("Boost"));

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task NumberConditionIsNotSupportedForBooleanOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostBoolean(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Number",
            new JsonObject { ["min"] = 1, ["max"] = 2 });

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ConditionNotSupportedForOperation);
    }

    [Fact]
    public async Task NumberConditionAcceptsRangeInsideIntegerOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Number",
            new JsonObject { ["min"] = 20, ["max"] = 25 });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await StoredCondition(entities.AutomationId, operation);
        Assert.Equal(20, stored.Configuration["min"]!.GetValue<double>());
        Assert.Equal(25, stored.Configuration["max"]!.GetValue<double>());
    }

    [Fact]
    public async Task NumberConditionRejectsRangeOutsideIntegerOperation()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Number",
            new JsonObject { ["min"] = 20, ["max"] = 500 });

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task OptionConditionAcceptsKnownOptions()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostOptions(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Option",
            new JsonObject { ["values"] = new JsonArray("Eco", "Comfort") });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task OptionConditionRejectsUnknownOption()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostOptions(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Option",
            new JsonObject { ["values"] = new JsonArray("Eco", "Boost") });

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task NumberConditionRejectsReversedRange()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);

        // Act
        var response = await PutCondition(client, entities.AutomationId, operation, "Number",
            new JsonObject { ["min"] = 2, ["max"] = 1 });

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, InvalidConditionConfiguration);
    }

    [Fact]
    public async Task ResultForMissingOperationIsNotFound()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();

        // Act
        var response = await PutResult(client, entities.AutomationId, Guid.NewGuid(), JsonValue.Create(true));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PatchRejectsResultValueOutOfRange()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);
        var request = new PatchAutomationRequest
        {
            Results = [CreateResult(operation, JsonValue.Create(500))]
        };

        // Act
        var response = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        await AssertError(response, HttpStatusCode.BadRequest, ValueNotAcceptedByOperation);
    }

    [Fact]
    public async Task PatchReplacesConditionsAndResultsWithTypedValues()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);
        var request = new PatchAutomationRequest
        {
            Conditions = [CreateCondition(operation, "Number", new JsonObject { ["min"] = 20, ["max"] = 25 })],
            Results = [CreateResult(operation, JsonValue.Create(50))]
        };

        // Act
        var response = await client.PatchAsync($"{Paths.AutomationPath}/{entities.AutomationId}", request.Serialize());

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var stored = await StoredResult(entities.AutomationId, operation);
        Assert.Equal(50, stored.Configuration["value"]!.GetValue<int>());
        await StoredCondition(entities.AutomationId, operation);
        await AssertExactlyOneConditionAndOneResult(entities.AutomationId);
    }

    [Fact]
    public async Task NumberConditionAndOperationResultAreReturnedByGetAndDisplay()
    {
        // Arrange
        var client = await CreateUser();
        var entities = await SetUpTestEntities();
        var operation = await PostInteger(entities.DeviceId);
        var automationId = await PostAutomation(
            entities.HomeId,
            [CreateCondition(operation, "Number", new JsonObject { ["min"] = 20, ["max"] = 25 })],
            [CreateResult(operation, JsonValue.Create(50))]);

        // Act
        var getResponse = await client.GetAsync($"{Paths.AutomationPath}/{automationId}");
        var displayResponse = await client.GetAsync($"{Paths.AutomationPath}/display?homeId={entities.HomeId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, displayResponse.StatusCode);

        var fromGet = JsonNode.Parse(await getResponse.Content.ReadAsStringAsync())!;
        AssertTypedChildren(fromGet, operation);

        var items = JsonNode.Parse(await displayResponse.Content.ReadAsStringAsync())!["items"]!.AsArray();
        var fromDisplay = items.Single(item => item!["id"]!.GetValue<Guid>() == automationId)!;
        AssertTypedChildren(fromDisplay, operation);
    }

    private static void AssertTypedChildren(JsonNode automation, Guid operationId)
    {
        var condition = Assert.Single(automation["conditions"]!.AsArray())!;
        Assert.NotEqual(Guid.Empty, condition["id"]!.GetValue<Guid>());
        Assert.Equal("Number", condition["type"]!.GetValue<string>());
        Assert.Equal(operationId, condition["operationId"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(condition["operationName"]!.GetValue<string>()));
        Assert.Equal(JsonValueKind.Number, condition["configuration"]!["min"]!.GetValueKind());
        Assert.Equal(JsonValueKind.Number, condition["configuration"]!["max"]!.GetValueKind());
        Assert.Equal(20, condition["configuration"]!["min"]!.GetValue<double>());
        Assert.Equal(25, condition["configuration"]!["max"]!.GetValue<double>());

        var result = Assert.Single(automation["results"]!.AsArray())!;
        Assert.NotEqual(Guid.Empty, result["id"]!.GetValue<Guid>());
        Assert.Equal("Operation", result["type"]!.GetValue<string>());
        Assert.Equal(operationId, result["operationId"]!.GetValue<Guid>());
        Assert.False(string.IsNullOrWhiteSpace(result["operationName"]!.GetValue<string>()));
        Assert.Equal(JsonValueKind.Number, result["configuration"]!["value"]!.GetValueKind());
        Assert.Equal(50, result["configuration"]!["value"]!.GetValue<int>());
    }

    private async Task AssertExactlyOneConditionAndOneResult(Guid automationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();

        var automation = await context.Automations
            .Include(automation => automation.Conditions)
            .Include(automation => automation.Results)
            .FirstAsync(automation => automation.Id == automationId);

        Assert.Single(automation.Conditions);
        Assert.Single(automation.Results);
    }

    private Task<Guid> PostBoolean(Guid deviceId) => PostOperation(deviceId, "Boolean", new JsonObject
    {
        ["jsonNames"] = new JsonArray("value"),
        ["isJson"] = true
    });

    private Task<Guid> PostInteger(Guid deviceId) => PostOperation(deviceId, "Integer", new JsonObject
    {
        ["min"] = 0,
        ["max"] = 100,
        ["jsonNames"] = new JsonArray("value"),
        ["isJson"] = true
    });

    private Task<Guid> PostOptions(Guid deviceId) => PostOperation(deviceId, "Options", new JsonObject
    {
        ["jsonNames"] = new JsonArray("value"),
        ["isJson"] = true,
        ["options"] = new JsonArray(
            new JsonObject { ["name"] = "Eco", ["value"] = "eco" },
            new JsonObject { ["name"] = "Comfort", ["value"] = "comfort" })
    });

    private static Task<HttpResponseMessage> PutResult(HttpClient client, Guid automationId, Guid operationId, JsonNode value)
    {
        var request = new PutResultRequest
        {
            Type = "Operation",
            OperationId = operationId,
            Configuration = new JsonObject { ["value"] = value }
        };

        return client.PutAsync($"{Paths.AutomationResultsPath}/{automationId}", request.Serialize());
    }

    private static Task<HttpResponseMessage> PutCondition(
        HttpClient client,
        Guid automationId,
        Guid operationId,
        string type,
        JsonObject configuration)
    {
        var request = new PutConditionRequest
        {
            OperationId = operationId,
            Type = type,
            Configuration = configuration
        };

        return client.PutAsync($"{Paths.AutomationConditionsPath}/{automationId}", request.Serialize());
    }

    private static async Task AssertError(HttpResponseMessage response, HttpStatusCode statusCode, string code)
    {
        Assert.Equal(statusCode, response.StatusCode);

        var body = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        var codes = body["errors"]!.AsArray().Select(error => error!["code"]!.GetValue<string>());

        Assert.Contains(code, codes);
    }

    private async Task<AutomationResult> StoredResult(Guid automationId, Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();

        var automation = await context.Automations
            .Include(automation => automation.Results)
            .FirstAsync(automation => automation.Id == automationId);

        return Assert.Single(automation.Results, result => result.OperationId == operationId);
    }

    private async Task<AutomationCondition> StoredCondition(Guid automationId, Guid operationId)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AutomationsContext>();

        var automation = await context.Automations
            .Include(automation => automation.Conditions)
            .FirstAsync(automation => automation.Id == automationId);

        return Assert.Single(automation.Conditions, condition => condition.OperationId == operationId);
    }
}
