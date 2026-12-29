using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Devices.Domain.Devices;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Factory;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Integration.Devices.Events;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.UpdateDevice;

public class UpdateDeviceHandler(
    TimeProvider timeProvider,
    IDeviceAccessService deviceAccessService,
    IRequestClient<RoomAccessRequest> roomAccessClient,
    IDeviceQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository,
    DeviceTileFactory tileFactory,
    ILogger<UpdateDeviceHandler> logger,
    IPublishMessageBus messageBus) : ICommandHandler<UpdateDeviceCommand>
{
    public async Task<Result> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var canManage = await deviceAccessService.CanManage(request.UserId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result.Failure(canManage.Errors);

        var device = await commandRepository.GetDeviceWithTile(request.DeviceId, cancellationToken);

        if (device is null)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Device not found.", request.UserId, request.DeviceId);
            return Result.Failure(UpdateDeviceErrors.DeviceNotFound);
        }

        if (!string.IsNullOrEmpty(request.Icon) && request.Icon != device.Icon && !DeviceIconCatalog.Keys.Contains(request.Icon))
            return Result.Failure(UpdateDeviceErrors.UnsupportedIcon);

        if (!await NameToChange(device, request, cancellationToken))
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Device name already used.", request.UserId, request.DeviceId);
            return Result.Failure(UpdateDeviceErrors.NameAlreadyUsed);
        }

        IconToChange(device, request.Icon);

        var roomToChangeSuccess = await RoomToChange(device, request, cancellationToken);
        if (!roomToChangeSuccess)
        {
            logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Room not found or access denied.", request.UserId, request.DeviceId);
            return Result.Failure(UpdateDeviceErrors.RoomNotFound);
        }

        if (request.TileType != DeviceTileType.Empty)
        {
            var tile = await tileFactory.Initialize(
                device,
                request.TileType,
                request.TileOperationId,
                request.TileDisplayableOperationId,
                request.TileConfiguration);

            if (tile.IsFailure)
            {
                logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] [TileType: {TileType}] Failed to set tile.", request.UserId, request.DeviceId, request.TileType);
                return Result.Failure(tile.Errors);
            }
        }

        if (request.PresenceType == DevicePresenceType.Default)
        {
            device.Presence.OperationId = null;
            device.Presence.Type = DevicePresenceType.Default;
        }
        else if (request.PresenceType == DevicePresenceType.BooleanOperation)
        {
            var presenceOperation = device.Operations.FirstOrDefault(x => x.Id == request.PresenceOperationId);

            if (presenceOperation == null)
            {
                logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Operation not found for presence.", request.UserId, request.DeviceId);
                return Result.Failure(UpdateDeviceErrors.PresenceOperationNotFound);
            }

            if (presenceOperation.Type != OperationType.Boolean)
            {
                logger.LogWarning("[UserId: {UserId}] [DeviceId: {DeviceId}] Invalid operation type for presence.", request.UserId, request.DeviceId);
                return Result.Failure(UpdateDeviceErrors.InvalidPresenceOperationType);
            }

            device.Presence.Operation = presenceOperation;
            device.Presence.OperationId = request.PresenceOperationId;
            device.Presence.Type = request.PresenceType;
        }

        var result = await commandRepository.UpdateDevice(device, cancellationToken);

        if (!result)
        {
            logger.LogError("[DeviceId: {DeviceId}] Failed to update device.", request.DeviceId);
            return Result.Failure(UpdateDeviceErrors.FailedToUpdate, result.Errors);
        }

        logger.LogInformation("[UserId: {UserId}] [DeviceId: {DeviceId}] Device updated successfully.", request.UserId, request.DeviceId);
        await messageBus.Publish(new DeviceConfigurationChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            DeviceId = request.DeviceId,
            ChangeType = DeviceConfigurationChangeType.Metadata,
            Change = DeviceChangeKind.Updated
        }, cancellationToken);
        return Result.Success();
    }


    private async Task<bool> RoomToChange(Device device, UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        if (request.RoomId == Guid.Empty)
            return true;

        if (request.RoomId == null)
        {
            device.RoomReferenceId = null;
            return true;
        }

        var roomRequest = new RoomAccessRequest()
        {
            HomeId = device.HomeReference.HomeId,
            RoomId = request.RoomId.Value
        };

        var hasRoomAccess = await roomAccessClient.GetResponse<RoomAccessResponse>(roomRequest, cancellationToken);

        if (hasRoomAccess.Message.IsSuccess)
        {
            device.RoomReferenceId = request.RoomId;
            return true;
        }

        return false;
    }

    private async Task<bool> NameToChange(Device device, UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        if (device.Name == request.Name)
            return true;

        if (string.IsNullOrEmpty(request.Name))
            return true;

        var nameAlreadyUsedBySomeDevice = await queryRepository
            .GetDeviceByName(device.HomeReference.HomeId, request.Name, cancellationToken);

        if (nameAlreadyUsedBySomeDevice != null)
            return false;

        device.Name = request.Name;
        return true;
    }

    private static void IconToChange(Device device, string icon)
    {
        if (device.Icon != icon && !string.IsNullOrEmpty(icon))
            device.Icon = icon;
    }
}
