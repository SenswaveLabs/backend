namespace Senswave.Devices.Api.ShareDevices.Features.DeviceSharings;

public record DeviceSharingListItem
{
    public Guid? SharingId { get; set; }

    public string FriendEmail { get; set; }

    public string SharingType { get; set; }
}
