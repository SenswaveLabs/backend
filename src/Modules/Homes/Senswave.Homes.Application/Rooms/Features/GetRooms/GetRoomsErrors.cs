namespace Senswave.Homes.Application.Rooms.Features.GetRooms;

internal class GetRoomsErrors
{
    public static Error RoomsNotFoundInHome = Error.NotFound("RoomsNotFoundInHome", "Rooms were not found in home.");

    public static Error AccessDeniedForUser = Error.NotFound("HomeNotFound", "Home was not found for user.");
}
