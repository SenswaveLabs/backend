namespace Senswave.TestInfrastructure.TestSetup.Models;

public class HomeSharingResponse
{
    [JsonPropertyName("sharingId")]
    public Guid SharingId { get; set; }
    
    [JsonPropertyName("friendEmail")]
    public string FriendEmail { get; set; }
    
    [JsonPropertyName("sharingType")]
    public string SharingType { get; set; }
}