using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Infrastructure.ShareHomes.Repositories;

internal class HomeSharingQueryRepository(HomesContext context)
    : IHomeSharingQueryRepository
{
    public async Task<bool> UserCanReadHome(Guid userId, Guid homeId, HomeSharingType lowestHomeSharingType, CancellationToken cancellationToken)
    {
        var isOwner = await context.Homes
            .Where(x => x.Id == homeId)
            .Where(x => x.OwnerId == userId)
            .AsNoTracking()
            .AnyAsync(cancellationToken);

        if (isOwner)
            return true;

        var hasGotPrivileges = await context.HomeSharings
            .Include(x => x.Home)
            .Where(x => x.Home.Id == homeId && x.UserId == userId && x.SharingType >= lowestHomeSharingType)
            .AsNoTracking()
            .AnyAsync(cancellationToken);

        return hasGotPrivileges;
    }

    public Task<bool> HomeHasBroker(Guid homeId, CancellationToken cancellationToken) => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.DataSourceId != Guid.Empty)
        .AsNoTracking()
        .AnyAsync(cancellationToken);

    public Task<HomeSharingInvitation?> GetInvitation(Guid friendId, Guid homeId, CancellationToken cancellationToken) => context.HomeInvitations
        .Where(x => x.HomeId == homeId)
        .Where(x => x.FriendId == friendId)
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<IList<HomeSharing>> GetSharingUsers(Guid homeId, CancellationToken cancellationToken) => await context.HomeSharings
        .Where(x => x.Home.Id == homeId)
        .ToListAsync(cancellationToken);

    public async Task<List<HomeSharing>> GetAllHomeSharingToUser(Guid userId, HomeSharingType privilege, CancellationToken cancellationToken) => await context.HomeSharings
        .Where(x => x.UserId == userId)
        .Where(x => x.SharingType >= privilege)
        .Include(x => x.Home)
        .ToListAsync(cancellationToken);
}
