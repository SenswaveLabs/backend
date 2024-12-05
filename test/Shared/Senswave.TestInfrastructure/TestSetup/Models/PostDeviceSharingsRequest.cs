namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostDeviceSharingsRequest
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;

    [JsonPropertyName("sharingType")]
    public string SharingType { get; set; } = string.Empty;

    [JsonPropertyName("friendEmail")]
    public string FriendEmail { get; set; } = string.Empty;
}