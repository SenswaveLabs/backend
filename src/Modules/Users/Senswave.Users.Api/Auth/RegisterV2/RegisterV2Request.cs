namespace Senswave.Users.Api.Auth.RegisterV2;

public class RegisterV2Request
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string? Source { get; set; }
}
