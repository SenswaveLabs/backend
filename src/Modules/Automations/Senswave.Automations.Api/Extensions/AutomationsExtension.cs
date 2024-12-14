using System.Text.Json;
using Senswave.Automations.Api.Features.PatchAutomation;
using Senswave.Automations.Api.Features.PostAutomation;
using Senswave.Automations.Application.Features.PatchAutomation;
using Senswave.Automations.Application.Features.PostAutomation;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Api.Extensions;

internal static class AutomationsExtension
{
    public static PostAutomationCommand ToCommand(this PostAutomationDto dto, Guid userId)
        => new PostAutomationCommand
        {
            UserId = userId,
            HomeId = dto.HomeId,

            Name = dto.Name,
            Description = dto.Description,
            Icon = dto.Icon,
            ConditionConnector = dto.ConditionConnector.ToConditionConnector(),
            Conditions = dto.Conditions.Select(x => x.ToCondition()).ToList(),
            Results = dto.Results.Select(x => x.ToResult()).ToList()
        };

    public static PatchAutomationCommand ToPatchCommand(this PatchAutomationDto dto, Guid automationId, Guid userId)
        => new PatchAutomationCommand
        {
            UserId = userId,
            AutomationId = automationId,
            Name = dto.Name,
            Description = dto.Description,
            Icon = dto.Icon,
            ConditionConnector = dto.ConditionConnector.ToConditionConnector(),
            Conditions = dto.Conditions.Select(x => x.ToCondition()).ToList(),
            Results = dto.Results.Select(x => x.ToResult()).ToList()
        };

    public static ConditionConnector ToConditionConnector(this string conditionConnector)
        => conditionConnector switch
        {
            "And" => ConditionConnector.And,
            "Or" => ConditionConnector.Or,
            _ => ConditionConnector.Null
        };
    
    public static AutomationResult ToResult(this PostResultItemDto resultItemDto)
        => new AutomationResult
        {
            OperationId = resultItemDto.OperationId,
            ValueToSend = resultItemDto.ValueToSend
        };
    
    public static AutomationCondition ToCondition(this PostConditionItemDto conditionItemDto)
        => new AutomationCondition
        {
            OperationId = conditionItemDto.OperationId,
            ConditionConfiguration = JsonDocument.Parse(conditionItemDto.ConditionConfiguration),
            ConditionType = ToConditionType(conditionItemDto.ConditionType)
        };

    public static ConditionType ToConditionType(this string conditionType)
        => conditionType switch
        {
            "BooleanCondition" => ConditionType.BooleanCondition,
            "NumberCondition" => ConditionType.NumberCondition,
            "TextCondition" => ConditionType.TextCondition,
            _ => ConditionType.None
        };


}