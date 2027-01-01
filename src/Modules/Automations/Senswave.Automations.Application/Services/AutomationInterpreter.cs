using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Runs;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.LastOperationValues;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Services;

public class AutomationInterpreter(
    IRequestClient<LastOperationValuesRequest> operationValueProvider,
    ConditionFactory conditionFactory)
    : IAutomationInterpreter
{
    public async Task<Result> Interpret(Automation automation, CancellationToken cancellationToken)
    {
        if (automation.Conditions.Count == 0)
            return Result.Success();

        // One request for all conditions, because the automation row stays locked until the run ends.
        var response = await operationValueProvider.GetResponse<LastOperationValuesResponse>(
            new LastOperationValuesRequest { OperationIds = [.. automation.Conditions.Select(x => x.OperationId)] },
            cancellationToken);

        foreach (var condition in automation.Conditions)
        {
            if (!response.Message.LastValues.TryGetValue(condition.OperationId, out var lastValue))
                return Result.Failure(AutomationRunErrors.ConditionValueMissing);

            var conditionMet = InterpretCondition(condition, lastValue.AsValue());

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
}
