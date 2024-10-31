namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PostDeviceSharingsRequest
{
    [JsonPropertyName("deviceSharings")]
    public IList<PostDeviceSharingItemDto> DeviceSharings { get; set; } = [];

    [JsonPropertyName("friendEmail")]
    public string FriendEmail { get; set; } = string.Empty;
    
    
    
    public static PostDeviceSharingsRequest PrepareRequest(IList<Guid> devices, IList<string> sharingType,
        string friendEmail = "admin@gmail.com")
        => new PostDeviceSharingsRequest
        {
            DeviceSharings = PrepareListOfSharingDetails(devices, sharingType),
            FriendEmail = friendEmail
        };

    private static List<PostDeviceSharingItemDto> PrepareListOfSharingDetails(IList<Guid> devices, IList<string> sharingTypes)
    {
        var sharingItemDtos = new List<PostDeviceSharingItemDto>(devices.Count);
        
        for (int i = 0; i < devices.Count; i++)
            sharingItemDtos.Add(new PostDeviceSharingItemDto
            {
                DeviceId = devices[i],
                SharingType = sharingTypes[i]
            });
        
        return sharingItemDtos;
    }
}