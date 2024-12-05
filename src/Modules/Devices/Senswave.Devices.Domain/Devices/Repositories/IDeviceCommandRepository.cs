using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.ShareDevices.Enums;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDeviceCommandRepository
{
    Task<Result> CreateDevice(Device device, CancellationToken cancellationToken);
    Task<Result> UpdateDevice(Device device, CancellationToken cancellationToken);
    Task<Result> DeleteDevice(Device device, CancellationToken cancellationToken);
    Task CreateDeviceSharing(Guid userId, Guid deviceId, DeviceSharingType invoke, CancellationToken cancellationToken);
    Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken);
}