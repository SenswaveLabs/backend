namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public static class AcceptHomeInvitationErrors
{
    public static Error InvitationNotFound =>
        Error.NotFound("InvitationNotFound", "Invitation not found in the database");
}