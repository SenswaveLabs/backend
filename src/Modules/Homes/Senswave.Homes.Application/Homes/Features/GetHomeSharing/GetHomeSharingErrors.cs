namespace Senswave.Homes.Application.Homes.Features.GetHomeSharing;

public static class GetHomeSharingErrors
{
    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Home with provided id not found in the database");
}