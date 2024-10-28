using Senswave.Homes.Domain.Rooms.Entities;

namespace Senswave.Homes.Domain.Rooms.Features.GetRooms;

public interface IGetRoomsRepository
{
    Task<bool> UserHasAccessToHome(Guid homeId, Guid userId);
    Task<List<Room>> GetRooms(Guid homeId);
}
