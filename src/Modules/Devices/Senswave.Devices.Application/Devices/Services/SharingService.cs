using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Services;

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