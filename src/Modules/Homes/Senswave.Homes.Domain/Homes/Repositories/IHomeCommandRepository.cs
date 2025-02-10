using Senswave.Abstractions.Resulting;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IHomeCommandRepository
{
    Task<Result> CreateHome(Home home, CancellationToken cancellationToken);
    Task<Result> UpdateHome(Home home, CancellationToken cancellationToken);
    Task<Result> RemoveHome(Guid homeId, CancellationToken cancellationToken);

    Task<Home?> GetHome(Guid homeId, CancellationToken cancellationToken);
    
    Task<List<Home>> GetHomes(Guid userId, int page, int size, CancellationToken cancellationToken);
    Task<bool> HomeExists(Guid userId, string name, CancellationToken cancellationToken);
    Task<int> CountHomeByDataSourceId(Guid dataSourceId, CancellationToken cancellationToken);
}