namespace Senswave.Devices.Api.ShareDevices.Features.PostDeviceSharings;

public class PostDeviceSharingsDto
{
    public Guid DeviceId { get; set; }
    public string SharingType { get; set; }
    public string FriendEmail { get; set; } = string.Empty;
}