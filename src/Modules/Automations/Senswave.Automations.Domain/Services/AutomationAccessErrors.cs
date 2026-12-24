namespace Senswave.Automations.Domain.Services;

public static class AutomationAccessErrors
{
    public static Error AutomationNotFound =>
        Error.NotFound("AutomationNotFound", "Automation with provided id not found in the database");

    public static Error AccessDenied =>
        Error.Forbidden("AccessDenied", "User does not have the right to do this");
}
