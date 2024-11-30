using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal sealed class HomesQueryRepository(HomesContext context) : IHomesQueryRepository
{
    public Task<Home?> GetHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.OwnerId == userId || x.HomeSharing.Any(x => x.UserId == userId && x.SharingType >= HomeSharingType.Get))
        .FirstOrDefaultAsync(cancellationToken);
}
