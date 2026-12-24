namespace Senswave.Automations.Application.Features.UpdateAutomation;

public static class UpdateAutomationErrors
{
    public static Error AutomationUpdateFailed =>
        Error.ServerError("AutomationUpdateFailed", "Failed to update automation in the database");
}
