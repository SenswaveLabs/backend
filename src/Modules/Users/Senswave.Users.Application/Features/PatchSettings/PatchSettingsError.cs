namespace Senswave.Users.Application.Features.PatchSettings;

internal class PatchSettingsError
{
    public static Error UserNotFound => Error.NotFound("UserNotFound", "User not found.");
}
