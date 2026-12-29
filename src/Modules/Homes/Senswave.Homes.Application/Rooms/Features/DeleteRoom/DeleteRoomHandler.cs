using Senswave.Homes.Domain.Rooms.Entities;
using Senswave.Homes.Domain.Rooms.Repositories;
using Senswave.Homes.Domain.Rooms.Services;
using Senswave.Integration.Devices.UnassignRoomDevices;

namespace Senswave.Homes.Application.Rooms.Features.DeleteRoom;

public class DeleteRoomHandler(
    TimeProvider timeProvider,
    IRoomAccessService accessService,
    IRoomQueryRepository queryRepository,
    IRoomCommandRepository commandRepository,
    IRequestClient<UnassignRoomDevicesRequest> unassignClient,
    IPublishMessageBus messageBus,
    ILogger<DeleteRoomHandler> logger)
    : ICommandHandler<DeleteRoomCommand>
{
    public async Task<Result> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManageHome(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] User has no access to delete the room.", request.UserId, request.HomeId);
            return Result<Room>.Failure(canManage.Errors);
        }

        var room = await queryRepository.GetRoom(request.HomeId, request.RoomId, cancellationToken);

        if (room is null)
        {
            logger.LogWarning("[RoomId: {RoomId}] [HomeId: {HomeId}] Room not found in home.", request.RoomId, request.HomeId);
            return Result.Failure(DeleteRoomErrors.RoomNotFound);
        }

        try
        {
            var unassignResponse = await unassignClient.GetResponse<UnassignRoomDevicesResponse>(new UnassignRoomDevicesRequest
            {
                HomeId = request.HomeId,
                RoomId = request.RoomId
            }, cancellationToken);

            if (unassignResponse.Message.IsFailure)
            {
                logger.LogError("[RoomId: {RoomId}] [HomeId: {HomeId}] Failed to unassign devices from room.", request.RoomId, request.HomeId);
                return Result.Failure(DeleteRoomErrors.UnassignDevicesFailed);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[RoomId: {RoomId}] [HomeId: {HomeId}] Exception while unassigning devices from room.", request.RoomId, request.HomeId);
            return Result.Failure(DeleteRoomErrors.UnassignDevicesFailed);
        }

        var result = await commandRepository.DeleteRoom(room, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[RoomId: {RoomId}] [HomeId: {HomeId}] Failed to delete room.", request.RoomId, request.HomeId);
            return Result.Failure(result.Errors);
        }

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Rooms,
            ResourceId = request.RoomId,
            Change = HomeChangeKind.Deleted
        }, cancellationToken);

        return Result.Success();
    }
}
