using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Features.GetRooms;

namespace Senswave.Homes.Infrastructure.Rooms.Features.GetRooms;

internal sealed class GetRoomsRepository(HomesContext context) : IGetRoomsRepository
{
    public Task<List<Room>> GetRooms(Guid homeId) => context.Rooms
        .Where(x => x.Home.Id == homeId)
        .AsNoTracking()
        .ToListAsync();

    public async Task<bool> UserHasAccessToHome(Guid homeId, Guid userId)
    {
        var isOwner = await context.Homes
            .Where(home => home.Id == homeId && home.OwnerId == userId)
            .AsNoTracking()
            .AnyAsync();

        if (isOwner)
            return true;
        
        var hasAccess = await context.HomeSharings
            .Where(x => x.Home.Id == homeId && x.UserId == userId)
            .AsNoTracking()
            .AnyAsync();

        return hasAccess;
    }
}
