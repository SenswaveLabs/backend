using Senswave.Automations.Application.Features.PutResultToAutomation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Extensions;

namespace Senswave.Automations.Api.Features.PutResultToAutomation;

internal static class PutResultExtension
{
    public static PutResultCommand ToCommand(this PutResultRequest request, Guid automationId, Guid userId) => new()
    {
        AutomationId = automationId,
        UserId = userId,
        Result = new AutomationResult
        {
            Type = request.Type.ToResultType(),
            OperationId = request.OperationId,
            Configuration = request.Configuration
        }
    };
}
