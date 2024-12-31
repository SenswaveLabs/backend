using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.UpdateDevice;

public class UpdateDeviceHandler(
    IDeviceAccessService deviceAccessService,
    IRequestClient<RoomAccessRequest> roomAccessClient,
    IDeviceQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository,
    IDeviceTileValidator deviceTileValidator,
    ILogger<UpdateDeviceHandler> logger) : ICommandHandler<UpdateDeviceCommand>
{
    public async Task<Result> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var canManage = await deviceAccessService.CanManage(request.OwnerId, request.DeviceId, cancellationToken);

        if (!canManage)
            return Result.Failure(UpdateDeviceErrors.DeviceNotFound, canManage.Errors);

        var device = await commandRepository.GetDeviceWithTile(request.DeviceId, cancellationToken);

        if (device is null)
            return Result.Failure(UpdateDeviceErrors.DeviceNotFound);

        if (!await NameToChange(device, request, cancellationToken))
            return Result.Failure([UpdateDeviceErrors.NameAlreadyUsed]);

        IconToChange(device, request.Icon);

        var roomToChangeSuccess = await RoomToChange(device, request, cancellationToken);
        if (!roomToChangeSuccess)
        {
            return Result.Failure([UpdateDeviceErrors.RoomNotFound]);
        }

        if (request.Type != device.Tile.Type && request.Type != DeviceTileType.Empty)
        {
            var validationResult = await deviceTileValidator.Validate(request.Type, request.Configuration);

            if (validationResult.IsFailure)
                return Result.Failure(validationResult.Errors);

            if (request.Type == DeviceTileType.None)
            {
                device.Tile.Operation = null;
                device.Tile.OperationId = null;
                device.Tile.Type = DeviceTileType.None;
                device.Tile.Configuration = validationResult.Data;
            }
            else if (request.Type == DeviceTileType.Switch)
            {
                var operation = device.Operations.FirstOrDefault(x => x.Id == request.OperationId);

                if (operation == null)
                    return Result.Failure([UpdateDeviceErrors.OperationNotFound]);

                if (operation.OperationType != OperationType.BooleanValue)
                    return Result.Failure([UpdateDeviceErrors.InvalidOperationType]);

                device.Tile.Operation = operation;
                device.Tile.OperationId = request.OperationId;
                device.Tile.Type = request.Type;
                device.Tile.Configuration = validationResult.Data;
            }
        }

        var result = await commandRepository.UpdateDevice(device, cancellationToken);

        if (!result)
        {
            logger.LogError("[Device: {deviceId}] Failed to update device.", request.DeviceId);
            return Result.Failure(UpdateDeviceErrors.FailedToUpdate, result.Errors);
        }

        return Result.Success();
    }

    private async Task<bool> RoomToChange(Device device, UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        if (!request.RoomId.HasValue || request.RoomId == Guid.Empty)
            return true;

        var roomRequest = new RoomAccessRequest()
        {
            HomeId = device.HomeReferenceId,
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
            .GetDeviceByName(device.HomeReferenceId, request.Name, cancellationToken);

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