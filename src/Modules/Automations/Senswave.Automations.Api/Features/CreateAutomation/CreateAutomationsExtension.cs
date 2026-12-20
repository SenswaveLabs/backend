using Senswave.Abstractions.Resulting;
using Senswave.Automations.Application.Features.CreateAutomation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Extensions;

namespace Senswave.Automations.Api.Features.CreateAutomation;

internal static class CreateAutomationsExtension
{
    public static CreateAutomationCommand ToCommand(this CreateAutomationRequest request, Guid userId) => new()
    {
        UserId = userId,
        HomeId = request.HomeId,

        Name = request.Name,
        Icon = request.Icon,
        Triggers = request.Triggers.Select(x => x.ToTrigger()).ToList(),
        Conditions = request.Conditions.Select(x => x.ToCondition()).ToList(),
        Results = request.Results.Select(x => x.ToResult()).ToList()
    };

    public static AutomationResult ToResult(this ResultDto dto) => new()
    {
        Type = dto.Type.ToResultType(),
        OperationId = dto.OperationId,
        Configuration = dto.Configuration
    };

    public static AutomationTrigger ToTrigger(this TriggerDto dto) => new()
    {
        Type = dto.Type.ToTriggerType(),
        OperationId = dto.OperationId,
        Configuration = dto.Configuration
    };

    public static AutomationCondition ToCondition(this ConditionDto dto) => new()
    {
        OperationId = dto.OperationId,
        Type = dto.Type.ToConditionType(),
        Configuration = dto.Configuration
    };

    public static AutomationCreatedResponse ToAutomationCreatedResponse(this Result<Automation> automation) => new()
    {
        Id = automation.Data.Id
    };
}
