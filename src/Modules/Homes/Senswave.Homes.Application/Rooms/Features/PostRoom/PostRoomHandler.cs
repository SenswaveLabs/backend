using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.Rooms.Services;

namespace Senswave.Homes.Application.Rooms.Features.PostRoom;

public sealed class PostRoomHandler(
    IRoomAccessService accessService,
    IRoomQueryRepository queryRepository,
    IRoomCommandRepository commandRespository) : ICommandHandler<PostRoomCommand, Room>
{
    public async Task<Result<Room>> Handle(PostRoomCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageHome(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
            return Result<Room>.Failure(canManage.Errors);

        var roomExists = await queryRepository.RoomExists(request.HomeId, request.Name, cancellationToken);

        if (roomExists)
            return Result<Room>.Failure([PostRoomError.RoomAlreadyExists]);
        
        var room = new Room
        {
            HomeId = request.HomeId,
            Name = request.Name,
        };

        var result = await commandRespository.CreateRoom(room, cancellationToken);

        if (!result)
            return Result<Room>.Failure(result.Errors);

        return Result<Room>.Success(room);
    }
}
