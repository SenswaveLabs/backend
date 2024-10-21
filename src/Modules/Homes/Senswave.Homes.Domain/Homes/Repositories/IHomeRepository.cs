using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IHomeRepository
{
    Task CreateAndSaveHome(Home home, CancellationToken cancellationToken);
    Task<Home?> GetHome(Guid userId, Guid homeId, CancellationToken cancellationToken);
    Task<Home?> GetHome(Guid homeId, CancellationToken cancellationToken);
    Task<Home?> GetTrackedHome(Guid userId, Guid homeId, CancellationToken cancellationToken);
    Task<List<Home>> GetHomes(Guid userId, int page, int size, CancellationToken cancellationToken);
    Task<bool> HomeExists(Guid userId, string name, CancellationToken cancellationToken);
    Task RemoveHomeAndSave(Home home, CancellationToken cancellationToken);
    Task UpdateAndSaveHome(Home home, CancellationToken cancellationToken);
    Task<bool> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken);
    Task<int> GetHomesUsingBroker(Guid brokerId, CancellationToken cancellationToken);
}