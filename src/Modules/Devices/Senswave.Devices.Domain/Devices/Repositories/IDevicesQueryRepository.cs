using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDevicesQueryRepository
{
    Task<List<Device>> GetDevicesWithOperations(Guid userId, Guid homeId, int page, int size, CancellationToken cancellation);
}
