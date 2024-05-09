using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IRoomRepository
{
    Task CreateAndSaveRoom(Room room, CancellationToken cancellationToken);
    Task<bool> RoomExists(Guid id, string name, CancellationToken cancellationToken);
}
