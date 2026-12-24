namespace Senswave.Users.Application.Auth.Google;

public class ExternalUserDataModel
{
    public string Email { get; set; } = string.Empty;

    public bool EmailVerified { get; set; }

    public string Subject { get; set; } = string.Empty;
}
