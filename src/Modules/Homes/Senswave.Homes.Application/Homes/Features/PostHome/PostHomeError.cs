namespace Senswave.Homes.Application.Homes.Features.PostHome;

public class PostHomeError
{
    public static Error NameAlreadyUsed 
        => Error.Conflict("NameAlreadyUsed", "Name already used by other home.");

    public static Error LimitOfHomesReached 
        => Error.Conflict("LimitOfHomesReached", "Limit of homes reached.");
}