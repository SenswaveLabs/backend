using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Features.GetRooms;

namespace Senswave.Homes.Application.Rooms.Features.GetRooms;

internal sealed class GetRoomsQueryHandler(IGetRoomsRepository roomsRepository) : IQueryHandler<GetRoomsQuery, List<Room>>
{
    public async Task<IResult<List<Room>>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
    {
        var userHasAccess = await roomsRepository.UserHasAccessToHome(request.HomeId, request.UserId);

        if (!userHasAccess)
            return Result<List<Room>>.Failure([GetRoomsErrors.AccessDeniedForUser]);

        var roomsInHome = await roomsRepository.GetRooms(request.HomeId);

        if (roomsInHome.Count == 0)
            return Result<List<Room>>.Failure([GetRoomsErrors.RoomsNotFoundInHome]);

        return Result<List<Room>>.Success(roomsInHome);
    }
}
