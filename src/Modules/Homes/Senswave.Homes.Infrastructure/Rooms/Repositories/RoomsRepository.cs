using Microsoft.EntityFrameworkCore;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Repositories;

namespace Senswave.Homes.Infrastructure.Rooms.Repositories;

internal sealed class RoomsRepository(HomesContext context) : IRoomRepository
{
    public Task CreateAndSaveRoom(Room room, CancellationToken cancellationToken)
    {
        context.Rooms.Add(room);
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAndSaveRoom(Room room, CancellationToken cancellationToken)
    {
        context.Attach(room); ;
        context.Entry(room).State = EntityState.Modified;
        return context.SaveChangesAsync(cancellationToken);
    }

    public Task<Room?> GetRoom(Guid roomId, Guid userId, CancellationToken cancellationToken)
        => context.Rooms
            .Include(r => r.Home) //Important to include the Home entity
            .Where(r => r.Id == roomId)
            .Where(r => r.Home.OwnerId == userId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Room?> GetRoom(Guid roomId, CancellationToken cancellationToken)
        => await context.Rooms
            .Include(x => x.Home)
            .FirstOrDefaultAsync(x => x.Id == roomId, cancellationToken);
        
    

    public Task<Room?> GetRoomToHome(Guid roomId, Guid homeId, Guid userId, CancellationToken cancellationToken)
        => context.Rooms
            .Include(r => r.Home) //Important to include the Home entity
            .Where(r => r.Id == roomId)
            .Where(r => r.Home.Id == homeId)
            .Where(r => r.Home.OwnerId == userId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> RoomExists(Guid homeId, string name, CancellationToken cancellationToken)
        => context.Rooms
        .AsNoTracking()
        .AnyAsync(r => r.Home.Id == homeId && r.Name == name, cancellationToken);
}
