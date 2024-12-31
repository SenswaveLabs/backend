namespace Senswave.Users.Application.Features.GetUser;

public class GetUserErrors
{
    public static Error UserNotFound => Error.NotFound("UserNotFound", "User not found.");
}
