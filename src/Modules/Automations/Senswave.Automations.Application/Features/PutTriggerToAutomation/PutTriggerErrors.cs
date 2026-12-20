namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public static class PutTriggerErrors
{
    public static Error AutomationNotFound
        => Error.NotFound("AutomationNotFound", "Automation with provided id does not found in the database");

    public static Error UserHasNoAccess
        => Error.NotFound("UserHasNoAccess", "Automation or operation not found or user has no access to it");

    public static Error DuplicateTrigger
        => Error.Conflict("DuplicateTrigger", "The automation already has a trigger on this operation");

    public static Error DatabaseError
        => Error.ServerError("DatabaseError", "Can not update automation with provided trigger");
}
