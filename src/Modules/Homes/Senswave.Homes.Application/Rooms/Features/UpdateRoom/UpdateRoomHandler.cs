using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.Rooms.Services;

namespace Senswave.Homes.Application.Rooms.Features.UpdateRoom;

public class UpdateRoomHandler(
    TimeProvider timeProvider,
    IRoomAccessService accessService,
    IRoomQueryRepository queryRepository,
    IRoomCommandRepository commandRepository,
    IPublishMessageBus messageBus)
    : ICommandHandler<UpdateRoomCommand>
{
    public async Task<Result> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var hasAccess = await accessService.CanManageHome(request.UserId, request.HomeId, cancellationToken);

        if (!hasAccess)
            return Result.Failure(hasAccess.Errors);

        var room = await queryRepository.GetRoom(request.HomeId, request.RoomId, cancellationToken);

        if (room is null)
            return Result.Failure(UpdateRoomErrors.RoomNotFound);

        if (!string.IsNullOrWhiteSpace(request.Name) && request.Name != room.Name)
        {
            var exists = await queryRepository.RoomExists(request.HomeId, request.Name, request.RoomId, cancellationToken);

            if (exists)
                return Result.Failure(UpdateRoomErrors.RoomAlreadyExists);

            room.Name = request.Name;
        }

        var update = await commandRepository.UpdateRoom(room, cancellationToken);

        if (!update)
            return Result.Failure(update.Errors);

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Rooms,
            ResourceId = request.RoomId,
            Change = HomeChangeKind.Updated
        }, cancellationToken);

        return Result.Success();
    }
}
