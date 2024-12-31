namespace Senswave.Users.Application.Features.UpdateSettings;

internal class UpdateSettingsError
{
    public static Error UserNotFound => Error.NotFound("UserNotFound", "User not found.");
}
