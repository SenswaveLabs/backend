namespace Senswave.Devices.Api.ShareDevices.Features.SetDeviceSharings;

public class SetDeviceSharingsRequest
{
    public Guid DeviceId { get; set; }
    public string SharingType { get; set; }
    public string FriendEmail { get; set; } = string.Empty;
}