namespace Senswave.Users.Application.Features.GetSettings;

public class GetUserErrors
{
    public static Error UserNotFound => Error.NotFound("UserNotFound", "User not found.");
}
