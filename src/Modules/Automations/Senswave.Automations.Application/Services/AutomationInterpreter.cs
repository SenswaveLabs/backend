using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Nodes;
using MassTransit;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Types.Condition;
using Senswave.Automations.Domain.Types.Condition.BooleanCondition;
using Senswave.Automations.Domain.Types.Condition.NumericCondition;
using Senswave.Automations.Domain.Types.Condition.TextCondition;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Integration.Devices.LastOperationValue;

namespace Senswave.Automations.Application.Services;

public class AutomationInterpreter(
    IRequestClient<LastOperationValueRequest> operationValueProvider)
    : IAutomationInterpreter
{
    public async Task<bool> Interpret(Automation automation)
    {
        foreach (var condition in automation.Conditions)
        {
            var lastValueMessage =
                await operationValueProvider.GetResponse<LastOperationValueResponse>(
                    LastValueRequest(condition.OperationId));

            if (lastValueMessage.Message.IsFailure)
                return false;

            var conditionEvaluation = InterpretCondition(condition, lastValueMessage.Message.LastValue);
            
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

    private bool InterpretCondition(AutomationCondition automationCondition, JsonNode operationPayload)
    {
        BaseCondition condition = ToCondition(automationCondition);

        //TODO: Refactor
        return false; // condition.Interpret(operationPayload);
    }

    private static BaseCondition ToCondition(AutomationCondition automationCondition) => automationCondition.ConditionType switch
    {
        // In this situation we know that one of these config maps to ConditionType
        AutomationConditionType.BooleanCondition =>
            JsonSerializer.Deserialize<BooleanCondition>(automationCondition.ConditionConfiguration),

        AutomationConditionType.NumberCondition =>
            JsonSerializer.Deserialize<NumericCondition>(automationCondition.ConditionConfiguration),

        AutomationConditionType.TextCondition => JsonSerializer.Deserialize<TextCondition>(automationCondition.ConditionConfiguration)
    };


    private static LastOperationValueRequest LastValueRequest(Guid operationId) => new()
    {
        OperationId = operationId
    };
}