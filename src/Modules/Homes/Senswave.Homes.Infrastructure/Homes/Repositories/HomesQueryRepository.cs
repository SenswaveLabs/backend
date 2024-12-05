using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal sealed class HomesQueryRepository(HomesContext context) : IHomesQueryRepository
{
    public Task<bool> CanDisplayHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.HomeSharings
        .Where(x => x.HomeId == homeId)
        .Where(x => x.UserId == userId && x.SharingType >= HomeSharingType.Display)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> CanManageHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.HomeSharings
        .Where(x => x.HomeId == homeId)
        .Where(x => x.UserId == userId && x.SharingType >= HomeSharingType.Manage)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<bool> IsHomeOwner(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.OwnerId == userId)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<Home?> GetHome(Guid userId, Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.OwnerId == userId || x.HomeSharing.Any(x => x.UserId == userId && x.SharingType >= HomeSharingType.Display))
        .FirstOrDefaultAsync(cancellationToken);

    public Task<Home?> GetHome(Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Where(x => x.Id == homeId)
        .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> IsHomeShared(Guid userId, Guid homeId) => context.HomeSharings
        .Where(x => x.HomeId == homeId)
        .Where(x => x.UserId == userId)
        .AsNoTracking()
        .AnyAsync();
}
