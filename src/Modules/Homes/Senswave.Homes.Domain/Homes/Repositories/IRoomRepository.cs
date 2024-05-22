using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IRoomRepository
{
    Task CreateAndSaveRoom(Room room, CancellationToken cancellationToken);
    Task<Room?> GetRoom(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<Room?> GetRoomToHome(Guid roomId, Guid homeId, Guid userId, CancellationToken cancellationToken);
    Task<bool> RoomExists(Guid id, string name, CancellationToken cancellationToken);
    Task UpdateAndSaveRoom(Room room, CancellationToken cancellationToken);
}
