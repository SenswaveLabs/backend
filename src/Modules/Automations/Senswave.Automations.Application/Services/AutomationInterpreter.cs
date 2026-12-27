using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.LastOperationValue;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Services;

public class AutomationInterpreter(
    IRequestClient<LastOperationValueRequest> operationValueProvider,
    ConditionFactory conditionFactory)
    : IAutomationInterpreter
{
    public async Task<Result> Interpret(Automation automation, CancellationToken cancellationToken)
    {
        foreach (var condition in automation.Conditions)
        {
            var lastValueMessage =
                await operationValueProvider.GetResponse<LastOperationValueResponse>(
                    LastValueRequest(condition.OperationId),
                    cancellationToken);

            if (lastValueMessage.Message.IsFailure)
                return Result.Failure(AutomationRunErrors.ConditionValueMissing);

            if (lastValueMessage.Message.HomeId != automation.HomesReference.HomeId)
                return Result.Failure(AutomationRunErrors.ConditionInAnotherHome);

            var conditionMet = InterpretCondition(
                condition,
                lastValueMessage.Message.LastValue.AsValue());

            if (conditionMet.IsFailure)
                return conditionMet;
        }

        return Result.Success();
    }

    private Result InterpretCondition(AutomationCondition automationCondition, JsonValue lastValue)
    {
        var condition = conditionFactory.Create(automationCondition);

        if (condition.IsFailure)
            return Result.Failure(AutomationRunErrors.InvalidCondition);

        return condition.Data.Check(lastValue)
            ? Result.Success()
            : Result.Failure(AutomationRunErrors.ConditionsNotMet);
    }

    private static LastOperationValueRequest LastValueRequest(Guid operationId) => new()
    {
        OperationId = operationId
    };
}
