namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostDeviceSharingItemDto
{
    [JsonPropertyName("deviceId")]
    public Guid DeviceId { get; set; } = Guid.Empty;
    
    [JsonPropertyName("sharingType")]
    public string SharingType { get; set; } = string.Empty;
}