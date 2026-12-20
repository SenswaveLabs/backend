using Senswave.Automations.Application.Features.PutConditionToAutomation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Extensions;

namespace Senswave.Automations.Api.Features.PutConditionToAutomation;

internal static class PutConditionExtension
{
    public static PutConditionCommand ToCommand(this PutConditionRequest request, Guid automationId, Guid userId) => new()
    {
        AutomationId = automationId,
        UserId = userId,
        AutomationCondition = new AutomationCondition
        {
            OperationId = request.OperationId,
            Type = request.Type.ToConditionType(),
            Configuration = request.Configuration
        }
    };
}
