using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.Rooms.Services;

namespace Senswave.Homes.Application.Rooms.Features.PatchRoom;

public class PatchRoomHandler(
    IRoomAccessService accessService,
    IRoomCommandRepository repository) 
    : ICommandHandler<PatchRoomCommand>
{
    public async Task<Result> Handle(PatchRoomCommand request, CancellationToken cancellationToken)
    {
        var hasAccess = await accessService.CanManage(request.UserId, request.RoomId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(hasAccess.Errors);

        var room = await repository.GetRoom(request.RoomId, cancellationToken);

        if (room is null)
            return Result.Failure(PatchRoomErrors.RoomNotFound);

        if (!string.IsNullOrWhiteSpace(request.Name))
            room.Name = request.Name;

        var update = await repository.UpdateRoom(room, cancellationToken);

        if (!update)
            return Result.Failure(update.Errors);

        return Result.Success();
    }
}
