using Senswave.Devices.Application.ShareDevices.Features.DeleteDeviceSharing;

namespace Senswave.Devices.Api.ShareDevices.Features.DeleteDeviceSharings;

internal static class DeleteDeviceSharingsExtensions
{
    internal static DeleteDeviceSharingCommand ToDeleteDeviceSharingsCommand(this Guid deviceSharingId, Guid userId) => new()
    {
        DeviceSharingId = deviceSharingId,
        UserId = userId
    };
}
