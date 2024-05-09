using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;

namespace Senswave.Homes.Infrastructure.Homes.Repositories;

internal sealed class RoomsRepository(HomeContext context) : IRoomRepository
{
    public async Task CreateAndSaveRoom(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Add(room);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> RoomExists(Guid homeId, string name, CancellationToken cancellationToken) 
        => context.Rooms
        .AsNoTracking()
        .AnyAsync(r => r.Home.Id == homeId && r.Name == name, cancellationToken);
}
