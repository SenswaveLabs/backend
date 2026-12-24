namespace Senswave.Automations.Application.Features.PutResultToAutomation;

public static class PutResultErrors
{
    public static Error DatabaseError => Error.ServerError("DatabaseError", "Can not update automation with provided result");
}
