using Senswave.Devices.Domain.Devices.Entities.Sharing;

namespace Senswave.Devices.Domain.Devices.Services;

public interface ISharingService
{
    public Task<bool> CheckPrivilege(Guid deviceId, Guid userId, Guid ownerId, DeviceSharingType sharingType, CancellationToken cancellationToken);
}