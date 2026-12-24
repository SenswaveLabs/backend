namespace Senswave.Users.Infrastructure.Errors;

public class ExternalUserServiceErrors
{
    public static readonly Error FailedToFindUser = Error.Failure("FailedToFindUser", "Failed to find user.");

    public static readonly Error ExternalUserLinkingFailed = Error.ServerError("ExternalUserLinkingFailed", "An error occurred while linking external user.");

    public static readonly Error FailedToCreateUser = Error.Failure("FailedToCreateUser", "Failed to create user.");

    public static readonly Error FailedToAttachUserInfo = Error.Failure("FailedToAttachUserInfo", "Failed to attach registration info to user.");

    public static readonly Error ExternalEmailNotVerified = Error.Failure("ExternalEmailNotVerified", "The email of the external account is not verified.");

    public static readonly Error ExternalAccountMismatch = Error.Failure("ExternalAccountMismatch", "The user is linked to a different external account.");

    public static readonly Error ExternalUserRegistrationFailed = Error.ServerError("ExternalUserRegistrationFailed", "An error occurred while registering external user.");
}
