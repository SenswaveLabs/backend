namespace Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;

public static class PostHomeInvitationErrors
{
    public static Error UserNotFound =>
        Error.NotFound("UserNotFound", "User with provided id not found in the database");

    public static Error HomeNotFound =>
        Error.NotFound("HomeNotFound", "Home with provided id not found in the database");
}