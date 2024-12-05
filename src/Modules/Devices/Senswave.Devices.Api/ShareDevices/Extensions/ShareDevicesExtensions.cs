using Senswave.Devices.Api.ShareDevices.Features.PostDeviceSharings;
using Senswave.Devices.Application.ShareDevices.Features.PostDeviceSharings;
using Senswave.Devices.Domain.ShareDevices.Extensions;

namespace Senswave.Devices.Api.ShareDevices.Extensions;

internal static class ShareDevicesExtensions
{
    public static PostDeviceSharingsCommand ToCommand(this PostDeviceSharingsDto dto, Guid userId) => new()
    {
        UserId = userId,
        FriendEmail = dto.FriendEmail,
        DeviceId = dto.DeviceId,
        SharingType = dto.SharingType.ToDeviceSharingType()
    };
}
