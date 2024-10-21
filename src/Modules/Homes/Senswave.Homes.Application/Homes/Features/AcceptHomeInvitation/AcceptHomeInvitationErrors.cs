namespace Senswave.Homes.Application.Homes.Features.AcceptHomeInvitation;

public static class AcceptHomeInvitationErrors
{
    public static Error InvitationNotFound =>
        Error.NotFound("InvitationNotFound", "Invitation not found in the database");
}