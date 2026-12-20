using Senswave.Automations.Application.Features.PutTriggerToAutomation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Extensions;

namespace Senswave.Automations.Api.Features.PutTriggerToAutomation;

internal static class PutTriggerExtension
{
    public static PutTriggerCommand ToCommand(this PutTriggerRequest request, Guid automationId, Guid userId) => new()
    {
        AutomationId = automationId,
        UserId = userId,
        AutomationTrigger = new AutomationTrigger
        {
            Type = request.Type.ToTriggerType(),
            OperationId = request.OperationId,
            Configuration = request.Configuration
        }
    };
}
