namespace Senswave.Automations.Application.Features.PutConditionToAutomation;

public static class PutConditionErrors
{
    public static Error ConditionsLimitReached
        => Error.Conflict("ConditionsLimitReached", "The automation has the maximum number of conditions");

    public static Error DatabaseError => Error.ServerError("DatabaseError", "Can not update automation with provided condition");
}
