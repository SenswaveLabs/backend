namespace Senswave.Homes.Application.Homes.Features.DeleteHomeSharing;

public static class DeleteHomeSharingErrors
{
    public static Error HomeSharingNotFound => Error.NotFound("HomeSharingNotFound",
        "HomeSharing with provided Id does not found in the database");
}