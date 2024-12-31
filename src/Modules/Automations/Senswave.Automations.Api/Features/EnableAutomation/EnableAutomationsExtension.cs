using Senswave.Automations.Application.Features.EnableAutomation;

namespace Senswave.Automations.Api.Features.EnableAutomation;

internal static class EnableAutomationsExtension
{
    public static EnableAutomationCommand ToCommand(this EnableAutomationRequest request, Guid userId, Guid automationId) => new()
    {
        AutomationId = automationId,
        UserId = userId,
        IsEnabled = request.IsEnabled
    };
}