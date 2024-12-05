
using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Domain.ShareDevices.Repositories;

public interface IDeviceSharingQueryRepository
{
    Task<Guid> GetHomeReferenceIdByDeviceId(Guid deviceId, CancellationToken cancellationToken);
    public Task<List<DeviceSharing>> GetSharingsByDeviceId(Guid deviceId, CancellationToken cancellationToken);
}
