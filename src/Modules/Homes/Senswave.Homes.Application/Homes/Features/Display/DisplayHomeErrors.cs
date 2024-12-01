namespace Senswave.Homes.Application.Homes.Features.Display;

internal sealed class DisplayHomeErrors
{
    public static Error HomeNotFound = Error.NotFound("HomeNotFound");

    public static Error HomeHasNoDataSourceReference = Error.Conflict("HomeHasNoDataSourceReference");

    public static Error FailedToGetHomeState = Error.Failure("FailedToGetHomeState");
}
