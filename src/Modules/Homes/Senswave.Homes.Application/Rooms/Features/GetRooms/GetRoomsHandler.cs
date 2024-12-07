using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.Rooms.Services;

namespace Senswave.Homes.Application.Rooms.Features.GetRooms;

internal sealed class GetRoomsHandler(
    IRoomAccessService accessService, 
    IRoomQueryRepository repository) : IQueryHandler<GetRoomsQuery, List<Room>>
{
    public async Task<Result<List<Room>>> Handle(GetRoomsQuery request, CancellationToken cancellationToken)
    {
        var hasAccess = await accessService.CanDisplayHome(request.UserId, request.HomeId, cancellationToken);

        if (!hasAccess)
            return Result<List<Room>>.Failure(GetRoomsErrors.AccessDeniedForUser, hasAccess.Errors);

        var roomsInHome = await repository.GetRooms(request.HomeId, cancellationToken);

        if (roomsInHome.Count == 0)
            return Result<List<Room>>.Failure([GetRoomsErrors.RoomsNotFoundInHome]);

        return Result<List<Room>>.Success(roomsInHome);
    }
}
