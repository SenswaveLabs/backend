using Senswave.Devices.Domain.Devices.Entities;

namespace Senswave.Devices.Domain.Devices.Repositories;

public interface IDevicesQueryRepository
{
    Task<List<Device>> GetDevicesWithTiles(Guid homeId, int page, int size, CancellationToken cancellationToken);
    Task<List<Device>> GetDevicesWithTiles(Guid homeId, CancellationToken cancellationToken);

    Task<Device?> GetDeviceWithTile(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Device?> GetDeviceWithTile(Guid deviceId, CancellationToken cancellationToken);

    Task<List<Device>> GetDevicesWithOperations(Guid homeId, int page, int size, CancellationToken cancellation);
    Task<Device?> GetDeviceWithOperation(Guid userId, Guid deviceId, CancellationToken cancellationToken);

    Task<Device?> GetDeviceByName(Guid userId, Guid homeId, string name, CancellationToken cancellationToken);
    Task<int> CountDevicesForHome(Guid homeId, CancellationToken cancellationToken);
    Task<Device?> GetDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Device?> GetDevice(Guid deviceId, CancellationToken cancellationToken);
    Task<Device?> GetWholeDevice(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Device?> GetDeviceWithOperationsAndTile(Guid userId, Guid deviceId, CancellationToken cancellationToken);

    Task<IList<Device>> GetAllDevicesForIds(List<Guid> ids, Guid userId, CancellationToken cancellationToken);

    Task<List<Guid>> GetDevicesByHome(Guid homeId, CancellationToken cancellationToken);
    Task<Device?> GetDeviceByOperationsIfTileOperationAction(List<Guid> operationIds, CancellationToken cancellationToken);
}
