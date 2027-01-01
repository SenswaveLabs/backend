namespace Senswave.Automations.Application.Features.PutResultToAutomation;

public static class PutResultErrors
{
    public static Error ResultsLimitReached
        => Error.Conflict("ResultsLimitReached", "The automation has the maximum number of results");

    public static Error DatabaseError => Error.ServerError("DatabaseError", "Can not update automation with provided result");
}
