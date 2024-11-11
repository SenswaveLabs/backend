using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal class HomeSharingRepository(HomesContext context) 
    : IHomeSharingRepository
{
    public async Task<bool> UserCanReadHome(Guid userId, Guid homeId, HomeSharingType? lowestHomeSharingType, CancellationToken cancellationToken)
    {
        var isOwner = await context.Homes
            .Where(x => x.Id == homeId)
            .Where(x => x.OwnerId == userId)
            .AsNoTracking()
            .AnyAsync(cancellationToken);
        
        if (isOwner)
            return true;

        if (lowestHomeSharingType == null)
            return false;
        
        var hasGotPrivileges = await context.HomeSharings
            .Include(x => x.Home)
            .Where(x => x.Home.Id == homeId && x.UserId == userId && x.SharingType >= lowestHomeSharingType)
            .AsNoTracking()
            .AnyAsync();

        return hasGotPrivileges;
    }

    public Task<bool> HomeHasBroker(Guid homeId)
        => context.Homes
        .Where(x => x.Id == homeId)
        .Where(x => x.DefaultBrokerId != Guid.Empty)
        .AsNoTracking()
        .AnyAsync();

    public async Task AddInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken)
    {
        await context.HomeInvitations.AddAsync(invitation, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<HomeSharingInvitation?> GetInvitation(Guid friendId, Guid homeId, HomeSharingType type, CancellationToken cancellationToken)
        => context.HomeInvitations
            .FirstOrDefaultAsync(x => x.HomeId == homeId && x.FriendId == friendId && x.Type == type,
                cancellationToken);

    public async Task<IList<HomeSharing>> GetSharingUsers(Guid homeId, CancellationToken cancellationToken)
        => await context.HomeSharings
            .Where(x => x.Home.Id == homeId)
            .ToListAsync(cancellationToken);

    public async Task<HomeSharingInvitation?> GetInvitationByPassword(Guid userId, string password,
        CancellationToken cancellationToken)
        => await context.HomeInvitations
            .FirstOrDefaultAsync(x => x.FriendId == userId && x.Password == password, cancellationToken);

    public async Task CreateHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken)
    {
        await context.HomeSharings.AddAsync(homeSharing, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
        
    

    public async Task DeleteInvitation(HomeSharingInvitation invitation, CancellationToken cancellationToken)
    {
        context.HomeInvitations.Remove(invitation);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<HomeSharing?> GetHomeSharing(Guid homeSharingId, CancellationToken cancellationToken)
        => await context.HomeSharings
            .Include(x => x.Home)
            .FirstOrDefaultAsync(x => x.Id == homeSharingId, cancellationToken);

    public async Task DeleteHomeSharing(HomeSharing homeSharing, CancellationToken cancellationToken)
    {
        context.HomeSharings.Remove(homeSharing);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<HomeSharing>> GetAllHomeSharingToUser(Guid userId, HomeSharingType privilege, CancellationToken cancellationToken)
        => await context.HomeSharings
            .Where(x => x.UserId == userId && x.SharingType >= privilege)
            .Include(x => x.Home)
            .ToListAsync(cancellationToken);

    public async Task<HomeSharing?> GetHomeSharingByHomeAndUser(Guid homeId, Guid userId, HomeSharingType privilege,
        CancellationToken cancellationToken)
        => await context.HomeSharings
            .Where(x => x.Home.Id == homeId && x.UserId == userId && x.SharingType >= privilege)
            .Include(x => x.Home)
            .FirstOrDefaultAsync(cancellationToken);


}
