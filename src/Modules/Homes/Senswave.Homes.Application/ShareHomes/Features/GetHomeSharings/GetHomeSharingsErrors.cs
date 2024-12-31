namespace Senswave.Homes.Application.ShareHomes.Features.GetHomeSharings;

public static class GetHomeSharingsErrors
{
    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Home with provided id not found in the database");
}