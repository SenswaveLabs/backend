using Senswave.Automations.Domain.Conditions;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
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
                    LastValueRequest(condition.OperationId));

            if (lastValueMessage.Message.IsFailure)
                return false;

            var conditionEvaluation = InterpretCondition(
                condition,
                lastValueMessage.Message.LastValue.AsValue());

            // ConditionConnector is Or => Only on true operation is enough to make whole condition true
            if (conditionEvaluation && automation.ConditionsConnector == AutomationConditionConnector.Or)
                return true;

            // ConditionConnector is And => Only one false operation is enough to make whole condition false
            if (!conditionEvaluation && automation.ConditionsConnector == AutomationConditionConnector.And)
                return false;
        }

        // ConditionConnector is Or and all conditionEvaluation are false
        if (automation.ConditionsConnector == AutomationConditionConnector.Or)
            return false;

        // ConditionConnector is And and all conditionEvaluation are true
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
