using System.Text.Json;
using Senswave.Automations.Api.Features.PatchAutomation;
using Senswave.Automations.Api.Features.PostAutomation;
using Senswave.Automations.Application.Features.PatchAutomation;
using Senswave.Automations.Application.Features.PostAutomation;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Api.Extensions;

internal static class AutomationsExtension
{
    public static PostAutomationCommand ToCommand(this PostAutomationDto dto, Guid userId) => new()
    {
        UserId = userId,
        HomeId = dto.HomeId,

        Name = dto.Name,
        Icon = dto.Icon,
        ConditionConnector = dto.ConditionConnector.ToAutomationConditionConnector(),
        Conditions = dto.Conditions.Select(x => x.ToCondition()).ToList(),
        Results = dto.Results.Select(x => x.ToResult()).ToList()
    };

    public static PatchAutomationCommand ToPatchCommand(this PatchAutomationDto dto, Guid automationId, Guid userId) => new()
    {
        UserId = userId,
        AutomationId = automationId,
        Name = dto.Name,
        Icon = dto.Icon,
        ConditionConnector = dto.ConditionConnector.ToAutomationConditionConnector(),
        Conditions = dto.Conditions.Select(x => x.ToCondition()).ToList(),
        Results = dto.Results.Select(x => x.ToResult()).ToList()
    };
    
    public static AutomationResult ToResult(this PostResultItemDto resultItemDto) => new()
    {
        OperationId = resultItemDto.OperationId,
        ValueToSend = resultItemDto.ValueToSend
    };
    
    public static AutomationCondition ToCondition(this PostConditionItemDto conditionItemDto) => new()
    {
        OperationId = conditionItemDto.OperationId,
        ConditionConfiguration = JsonDocument.Parse(conditionItemDto.ConditionConfiguration),
        ConditionType = conditionItemDto.ConditionType.ToAutomationConditionType()
    };
}