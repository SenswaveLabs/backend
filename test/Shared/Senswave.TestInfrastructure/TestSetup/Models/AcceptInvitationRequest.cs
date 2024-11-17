namespace Senswave.TestInfrastructure.TestSetup.Models;

public class AcceptInvitationRequest
{
    [JsonPropertyName("password")]
    public string? Password { get; set; } = string.Empty;
}