using Senswave.Homes.Domain.Homes.Entities.Sharing;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Rooms.Repositories;

namespace Senswave.Homes.Application.Rooms.Features.PatchRoom;

public class PatchRoomHandler(
    IRoomRepository repository,
    IHomeSharingRepository sharingRepository) 
    : ICommandHandler<PatchRoomCommand>
{
    public async Task<IResult> Handle(PatchRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await repository.GetRoom(request.RoomId, cancellationToken);

        if (room is null)
            return Result.Failure([PatchRoomErrors.RoomNotFound]);

        var home = room.Home;
        
        // Check if user is owner of the home OR has got privilege to patch the room
        if (home.OwnerId != request.UserId)
        {
            var homeSharing = await sharingRepository.GetHomeSharingByHomeAndUser(home.Id, request.UserId,
                HomeSharingType.Manage, cancellationToken);
            
            if (homeSharing is null)
                return Result.Failure([PatchRoomErrors.RoomNotFound]);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
            room.Name = request.Name;

        await repository.UpdateAndSaveRoom(room, cancellationToken);

        return Result.Success();
    }
}
