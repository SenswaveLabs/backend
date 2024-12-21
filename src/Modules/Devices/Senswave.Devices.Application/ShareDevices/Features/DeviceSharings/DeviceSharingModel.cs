using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;

public class DeviceSharingModel
{
    public Guid? SharingId { get; set; }

    public string FriendEmail { get; set; }

    public DeviceSharingType SharingType { get; set; }
}