namespace Senswave.Devices.Api.Devices.Features.PostDeviceSharings;

public class PostDeviceSharingsDto
{
    public IList<PostDeviceSharingsItemDto> DeviceSharings { get; set; } = [];

    public string FriendEmail { get; set; } = string.Empty;
}