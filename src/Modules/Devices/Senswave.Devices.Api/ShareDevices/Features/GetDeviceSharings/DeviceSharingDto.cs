namespace Senswave.Devices.Api.ShareDevices.Features.GetDeviceSharings;

public record DeviceSharingDto
{
    public Guid? SharingId { get; set; }

    public string FriendEmail { get; set; }

    public string SharingType { get; set; }
}
