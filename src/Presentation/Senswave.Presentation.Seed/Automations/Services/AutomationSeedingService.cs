using Senswave.Abstractions.Resulting;
using Senswave.Automations.Api.Features.CreateAutomation;
using Senswave.Presentation.Seed.Automations.Clients;
using Senswave.Presentation.Seed.Automations.Interfaces;
using System.Text.Json.Nodes;

namespace Senswave.Presentation.Seed.Automations.Services;

public class AutomationSeedingService(
    IAutomationClient automationClient,
    ILogger<AutomationSeedingService> logger) : IAutomationSeedingService
{

    private readonly string _booleanCondition = "Boolean";
    private readonly string _optionCondition = "Option";

    public async Task<Result> SeedMovementDetection(
        string accessToken,
        Guid homeId,
        Guid movementId,
        Guid controllerStateId,
        Guid controllerOptionId,
        Guid controllerBrightnessId)
    {
        var movementCondition = CreateCondition(movementId, _booleanCondition, new JsonObject { ["value"] = true });
        var isOnCondition = CreateCondition(controllerStateId, _booleanCondition, new JsonObject { ["value"] = true });

        // Values must be accepted by the seeded controller: its modes are options and its brightness ranges from 0 to 1.
        var changeOptionResult = CreateResult(controllerOptionId, JsonValue.Create("loading"));
        var changeBrightnessResult = CreateResult(controllerBrightnessId, JsonValue.Create(1));

        var automation = new CreateAutomationRequest
        {
            HomeId = homeId,
            Icon = "bulb",
            Name = "Movement Detection",
            Triggers = [CreateTrigger(movementCondition.OperationId)],
            Conditions = [movementCondition, isOnCondition],
            Results = [changeOptionResult, changeBrightnessResult],
        };
        try
        {
            await automationClient.CreateAutomation(accessToken, automation);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeId: {HomeId}] Error seeding Movement Detection Automation.", homeId);
            return Result.Failure();
        }

        return Result.Success();
    }

    public async Task<Result> SeedDiscoMode(
        string accessToken,
        Guid homeId,
        Guid controllerOptionId,
        Guid controllerBrightnessId)
    {
        var discoOptionCondition = CreateCondition(controllerOptionId, _optionCondition,
            new JsonObject { ["values"] = new JsonArray("color", "rgb", "loading") });

        var changeBrightnessResult = CreateResult(controllerBrightnessId, JsonValue.Create(1));
        var automation = new CreateAutomationRequest
        {
            HomeId = homeId,
            Icon = "happy-outline",
            Name = "Disco Mode",
            Triggers = [CreateTrigger(discoOptionCondition.OperationId)],
            Conditions = [discoOptionCondition],
            Results = [changeBrightnessResult]
        };

        try
        {
            var automationCreatedResponse = await automationClient.CreateAutomation(accessToken, automation);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeId: {HomeId}] Error seeding Disco Mode Automation.", homeId);
            return Result.Failure();
        }

        return Result.Success();
    }


    private static TriggerDto CreateTrigger(Guid operationId) => new()
    {
        Type = "Operation",
        OperationId = operationId,
        Configuration = []
    };

    private static ConditionDto CreateCondition(Guid operationId, string conditionType, JsonObject configuration) => new()
    {
        OperationId = operationId,
        Type = conditionType,
        Configuration = configuration
    };

    private static ResultDto CreateResult(Guid operationId, JsonValue value) => new()
    {
        Type = "Operation",
        OperationId = operationId,
        Configuration = new JsonObject { ["value"] = value }
    };
}
