namespace Senswave.Users.Application.Auth.Google;

public class GoogleAuthCommand : ICommand
{
    public string Code { get; set; } = string.Empty;
}
