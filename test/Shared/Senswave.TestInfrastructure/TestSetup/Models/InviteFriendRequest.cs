namespace Senswave.TestInfrastructure.TestSetup.Models;

public class InviteFriendRequest
{
    [JsonPropertyName("homeId")]
    public Guid HomeId { get; set; }

    [JsonPropertyName("friendEmail")]
    public string FriendEmail { get; set; } = string.Empty;
    
    [JsonPropertyName("sharingType")]
    public string SharingType { get; set; } = string.Empty;
}