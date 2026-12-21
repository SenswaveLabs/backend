using Senswave.Automations.Application.Features.UpdateAutomation;

namespace Senswave.Automations.Api.Features.UpdateAutomation;

internal static class UpdateAutomationsExtension
{
    public static UpdateAutomationCommand ToCommand(this UpdateAutomationRequest request, Guid userId, Guid automationId) => new()
    {
        UserId = userId,
        AutomationId = automationId,
        Name = request.Name,
        Icon = request.Icon
    };
}
