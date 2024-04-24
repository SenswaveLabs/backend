using Senswave.Shared.Resulting;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public static class PatchHomeError
{
    public static Error HomeNotFound => Error.NotFound("HomeNotFound", "Home not found in the database");
    public static Error LocationNotFound => Error.NotFound("LocationNotFound", "Location not found in the database");
}