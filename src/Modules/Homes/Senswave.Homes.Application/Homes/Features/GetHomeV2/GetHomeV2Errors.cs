namespace Senswave.Homes.Application.Homes.Features.GetHomeV2;

public static class GetHomeV2Errors
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home not found in the database");
}
