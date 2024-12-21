namespace Senswave.Devices.Api.ShareDevices.Features.PutDeviceSharings;

public class PutDeviceSharingsDto
{
    public Guid DeviceId { get; set; }
    public string SharingType { get; set; }
    public string FriendEmail { get; set; } = string.Empty;
}