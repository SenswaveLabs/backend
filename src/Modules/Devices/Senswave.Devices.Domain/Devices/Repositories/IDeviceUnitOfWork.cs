using Senswave.Abstractions.Persistence;
using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDeviceUnitOfWork : IUnitOfWork
{
    Task<Result<Device>> LockDevice(Guid deviceId, CancellationToken cancellationToken);
}
