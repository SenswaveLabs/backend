using Senswave.Devices.Api.ShareDevices.Features.DeviceSharings;
using Senswave.Devices.Api.ShareDevices.Features.PutDeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.DeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.PutDeviceSharings;
using Senswave.Devices.Domain.ShareDevices.Extensions;

namespace Senswave.Devices.Api.ShareDevices.Extensions;

internal static class ShareDevicesExtensions
{
    public static PutDeviceSharingsCommand ToCommand(this PutDeviceSharingsDto dto, Guid userId) => new()
    {
        UserId = userId,
        FriendEmail = dto.FriendEmail,
        DeviceId = dto.DeviceId,
        SharingType = dto.SharingType.ToDeviceSharingType()
    };

    public static DeviceSharingListItem ToListItem(this DeviceSharingModel model) => new()
    {
        SharingId = model.SharingId,
        FriendEmail = model.FriendEmail,
        SharingType = model.SharingType.FromDeviceSharingType()
    };
}
