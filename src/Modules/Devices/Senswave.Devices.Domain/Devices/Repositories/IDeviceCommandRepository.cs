using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDeviceCommandRepository
{
    Task<Device> SaveDevice(Device device, CancellationToken cancellationToken);
    Task UpdateDevice(Device device, CancellationToken cancellationToken);
    Task DeleteDevice(Device device, CancellationToken cancellationToken);
    Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken);
}