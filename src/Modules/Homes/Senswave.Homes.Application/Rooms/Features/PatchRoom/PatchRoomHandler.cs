using Senswave.Homes.Domain.Rooms.Repositories;

namespace Senswave.Homes.Application.Rooms.Features.PatchRoom;

public class PatchRoomHandler(IRoomRepository repository) : ICommandHandler<PatchRoomCommand>
{
    public async Task<IResult> Handle(PatchRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await repository.GetRoom(request.RoomId, request.UserId, cancellationToken);

        if (room is null)
            return Result.Failure([PatchRoomErrors.RoomNotFound]);

        if (!string.IsNullOrWhiteSpace(request.Name))
            room.Name = request.Name;

        await repository.UpdateAndSaveRoom(room, cancellationToken);

        return Result.Success();
    }
}
