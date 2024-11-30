
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IHomesQueryRepository
{
    Task<Home?> GetHome(Guid userId, Guid homeId, CancellationToken cancellationToken);
}
