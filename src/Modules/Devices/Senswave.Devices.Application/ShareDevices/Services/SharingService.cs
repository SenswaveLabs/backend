using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Devices.Domain.ShareDevices.Services;

namespace Senswave.Devices.Application.ShareDevices.Services;

public class SharingService(IDeviceSharingRepository sharingRepository) : ISharingService
{
    public async Task<bool> CheckPrivilege(Guid deviceId, Guid userId, Guid ownerId, DeviceSharingType sharingType, CancellationToken cancellationToken)
    {
        if (userId == ownerId)
            return true;

        var deviceSharing = await sharingRepository.GetDeviceSharing(deviceId, userId,
            sharingType, cancellationToken);

        return deviceSharing != null;
    }
}