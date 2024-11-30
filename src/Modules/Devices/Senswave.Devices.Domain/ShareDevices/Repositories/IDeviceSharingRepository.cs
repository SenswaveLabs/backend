using Senswave.Devices.Domain.ShareDevices.Entites;

namespace Senswave.Devices.Domain.ShareDevices.Repositories;

public interface IDeviceSharingRepository
{
    public Task<DeviceSharing?> GetDeviceSharing(Guid deviceSharing, CancellationToken cancellationToken);

    public Task<DeviceSharing?> GetDeviceSharing(Guid deviceId, Guid userId, DeviceSharingType lowestSharingType,
        CancellationToken cancellationToken);
    public Task DeleteDeviceSharing(DeviceSharing deviceSharing, CancellationToken cancellationToken);
    public Task<IList<DeviceSharing>> GetAllDeviceSharings(Guid deviceId, CancellationToken cancellationToken);

    public Task SaveSharings(List<DeviceSharing> deviceSharings, CancellationToken cancellationToken);

    public Task<bool> CheckPrivilegeForFewDevices(IList<Guid> deviceIds, Guid userId, DeviceSharingType sharingType);

}