namespace Senswave.Devices.Api.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsDto
{
    public IList<PostDeviceSharingsItemDto> DeviceSharings { get; set; } = [];

    public string FriendEmail { get; set; } = string.Empty;
}