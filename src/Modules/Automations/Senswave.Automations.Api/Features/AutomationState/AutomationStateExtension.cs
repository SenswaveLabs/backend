using Senswave.Automations.Application.Features.EnableAutomation;

namespace Senswave.Automations.Api.Features.EnableAutomation;

internal static class AutomationStateExtension
{
    public static AutomationStateCommand ToCommand(this AutomationStateRequest request, Guid userId, Guid automationId) => new()
    {
        AutomationId = automationId,
        UserId = userId,
        IsEnabled = request.IsEnabled
    };
}