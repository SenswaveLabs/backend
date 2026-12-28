namespace Senswave.Automations.Application.Features.AutomationState;

public static class AutomationStateErrors
{
    public static Error UpdateFailed =>
        Error.Failure("UpdateFailed", "Failed to update automation");
}
