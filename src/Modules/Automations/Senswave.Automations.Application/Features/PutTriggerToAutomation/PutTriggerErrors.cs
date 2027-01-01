namespace Senswave.Automations.Application.Features.PutTriggerToAutomation;

public static class PutTriggerErrors
{
    public static Error TriggersLimitReached
        => Error.Conflict("TriggersLimitReached", "The automation has the maximum number of triggers");

    public static Error DuplicateTrigger
        => Error.Conflict("DuplicateTrigger", "The automation already has a trigger on this operation");

    public static Error DatabaseError
        => Error.ServerError("DatabaseError", "Can not update automation with provided trigger");
}
