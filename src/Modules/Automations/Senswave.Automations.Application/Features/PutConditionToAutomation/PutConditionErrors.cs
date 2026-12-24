namespace Senswave.Automations.Application.Features.PutConditionToAutomation;

public static class PutConditionErrors
{
    public static Error DatabaseError => Error.ServerError("DatabaseError", "Can not update automation with provided condition");
}
