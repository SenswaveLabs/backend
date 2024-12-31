using Senswave.Devices.Application.ShareDevices.Features.SetDeviceSharing;
using Senswave.Devices.Domain.ShareDevices.Extensions;

namespace Senswave.Devices.Api.ShareDevices.Features.SetDeviceSharings;

internal static class SetDeviceSharingsExtensions
{
    internal static SetDeviceSharingsCommand ToCommand(this SetDeviceSharingsRequest request, Guid userId) => new()
    {
        UserId = userId,
        FriendEmail = request.FriendEmail,
        DeviceId = request.DeviceId,
        SharingType = request.SharingType.ToDeviceSharingType()
    };
}
