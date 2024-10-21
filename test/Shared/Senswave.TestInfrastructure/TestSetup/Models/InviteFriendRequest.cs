namespace Senswave.TestInfrastructure.TestSetup.Models;

public class InviteFriendRequest
{
    [JsonPropertyName("friendEmail")]
    public string FriendEmail { get; set; } = string.Empty;
    
    [JsonPropertyName("sharingType")]
    public string SharingType { get; set; } = string.Empty;
}