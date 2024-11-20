using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Domain.ShareDevices.Services;

public interface ISharingService
{
    public Task<bool> CheckPrivilege(Guid deviceId, Guid userId, Guid ownerId, DeviceSharingType sharingType, CancellationToken cancellationToken);
}