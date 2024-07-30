namespace Senswave.TestInfrastructure.TestSetup.Models;

public record StartClientRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}
