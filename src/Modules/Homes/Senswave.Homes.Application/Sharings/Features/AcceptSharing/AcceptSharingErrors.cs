namespace Senswave.Homes.Application.Sharings.Features.AcceptSharing;

public static class AcceptSharingErrors
{
    public static Error TooManyUsersInHome =>
        Error.Conflict("TooManyUsersInHome", "Too many users in the home");

    public static Error InvitationNotFound =>
        Error.NotFound("InvitationNotFound", "Invitation not found in the database");
}