using Senswave.Abstractions.Resulting;

namespace Senswave.Automations.Application.Features.GetAutomations;

public static class GetAutomationsErrors
{
    public static Error AutomationsNotFound => Error.NotFound("AutomationsNotFound",
        "Automations for home with provided id not found or you do not have proper privilege to get them");
}