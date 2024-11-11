using Senswave.Devices.Domain.Devices.Entities.Sharing;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDeviceSharingRepository
{
    public Task<DeviceSharing?> GetDeviceSharing(Guid deviceSharing, CancellationToken cancellationToken);

    public Task<DeviceSharing?> GetDeviceSharing(Guid deviceId, Guid userId, DeviceSharingType lowestSharingType,
        CancellationToken cancellationToken);
    public Task DeleteDeviceSharing(DeviceSharing deviceSharing, CancellationToken cancellationToken);
    public Task<IList<DeviceSharing>> GetAllDeviceSharings(Guid deviceId, CancellationToken cancellationToken);

    public Task SaveSharings(List<DeviceSharing> deviceSharings, CancellationToken cancellationToken);
    
}