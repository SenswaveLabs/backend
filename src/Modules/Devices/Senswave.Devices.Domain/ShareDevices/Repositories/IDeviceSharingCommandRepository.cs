using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Domain.ShareDevices.Repositories;

public interface IDeviceSharingCommandRepository
{
    public Task<DeviceSharing?> GetDeviceSharing(Guid deviceSharing, CancellationToken cancellationToken);

    public Task<Result> DeleteDeviceSharing(DeviceSharing deviceSharing, CancellationToken cancellationToken);

    public Task<Result> CreateDeviceSharing(Guid friendId, Guid deviceId, DeviceSharingType deviceSharing, CancellationToken cancellationToken);

    public Task<bool> CheckPrivilegeForFewDevices(IList<Guid> deviceIds, Guid userId, DeviceSharingType sharingType);

}