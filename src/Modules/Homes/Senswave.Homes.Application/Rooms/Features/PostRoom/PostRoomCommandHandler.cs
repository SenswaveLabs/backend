using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.ShareHomes.Enums;
using Senswave.Homes.Domain.ShareHomes.Repositories;

namespace Senswave.Homes.Application.Rooms.Features.PostRoom;

public sealed class PostRoomCommandHandler(IRoomRepository repository,
    IHomeRepository homeRepository,
    IHomeSharingRepository sharingRepository,
    ILogger<PostRoomCommandHandler> logger) : ICommandHandler<PostRoomCommand, Room>
{
    public async Task<IResult<Room>> Handle(PostRoomCommand request, CancellationToken cancellationToken)
    {
        var home = await homeRepository.GetHome(request.HomeId, cancellationToken);

        if (home is null)
            return Result<Room>.Failure([PostRoomError.HomeNotFound]);
        
        // Check if User is owner of the home OR have got privileges to post rooms
        if (home.OwnerId != request.UserId)
        {
            var homeSharing = await sharingRepository.GetHomeSharingByHomeAndUser(home.Id, request.UserId,
                HomeSharingType.Manage, cancellationToken);
            
            if (homeSharing is null)
                return Result<Room>.Failure([PostRoomError.HomeNotFound]);
        }
        
        
        var roomExists = await repository.RoomExists(home.Id, request.Name, cancellationToken);

        if (roomExists)
        {
            return Result<Room>.Failure([PostRoomError.RoomAlreadyExists]);
        }

        var room = new Room
        {
            Home = home,
            Name = request.Name,
        };

        await repository.CreateAndSaveRoom(room, cancellationToken);

        logger.LogInformation("Room {roomName} successfully added", room.Name);

        return Result<Room>.Success(room);
    }
}
