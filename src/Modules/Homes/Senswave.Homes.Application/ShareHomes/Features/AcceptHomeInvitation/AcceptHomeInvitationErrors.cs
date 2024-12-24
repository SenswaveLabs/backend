namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public static class AcceptHomeInvitationErrors
{
    public static Error TooManyUsersInHome =>
        Error.Conflict("TooManyUsersInHome", "Too many users in the home");

    public static Error InvitationNotFound =>
        Error.NotFound("InvitationNotFound", "Invitation not found in the database");
}