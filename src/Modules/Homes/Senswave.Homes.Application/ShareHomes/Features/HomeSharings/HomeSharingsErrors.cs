namespace Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

public static class HomeSharingsErrors
{
    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Home with provided id not found in the database");
}