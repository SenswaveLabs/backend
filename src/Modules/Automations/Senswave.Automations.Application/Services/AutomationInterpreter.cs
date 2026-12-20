using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Devices.LastOperationValue;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Services;

public class AutomationInterpreter(
    IRequestClient<LastOperationValueRequest> operationValueProvider,
    ConditionFactory conditionFactory)
    : IAutomationInterpreter
{
    public async Task<bool> Interpret(Automation automation, CancellationToken cancellationToken)
    {
        foreach (var condition in automation.Conditions)
        {
            var lastValueMessage =
                await operationValueProvider.GetResponse<LastOperationValueResponse>(
                    LastValueRequest(condition.OperationId),
                    cancellationToken);

            if (lastValueMessage.Message.IsFailure)
                return false;

            var conditionMet = InterpretCondition(
                condition,
                lastValueMessage.Message.LastValue.AsValue());

            if (!conditionMet)
                return false;
        }

        return true;
    }

    private bool InterpretCondition(AutomationCondition automationCondition, JsonValue lastValue)
    {
        var condition = conditionFactory.Create(automationCondition);
        return condition.IsSuccess && condition.Data.Check(lastValue);
    }

    private static LastOperationValueRequest LastValueRequest(Guid operationId) => new()
    {
        OperationId = operationId
    };
}
