using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.ShareDevices.Entites;
using Senswave.Devices.Domain.ShareDevices.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.PatchDevice;

public class PatchDeviceHandler(IRequestClient<HomeAccessRequest> homeAccessClient,
                                IRequestClient<RoomAccessRequest> roomAccessClient,
                                IDevicesQueryRepository queryRepository,
                                IDeviceCommandRepository commandRepository,
                                IDeviceSharingRepository deviceSharingRepository,
                                IDeviceTileValidator deviceTileValidator) : ICommandHandler<PatchDeviceCommand>
{

    private static string _manageHomeSharingType = "Manage";
    
    public async Task<Result> Handle(PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        // Check if the device exists in the database
        var device = await queryRepository.GetDeviceWithOperationsAndTile(request.OwnerId, request.DeviceId, cancellationToken);

        if (device == null)
        {
            // Check if the user has got enough privilege to patch device
            var deviceSharing = await deviceSharingRepository.GetDeviceSharing(request.DeviceId, request.OwnerId,
                DeviceSharingType.Manage, cancellationToken);
            
            if (deviceSharing == null)
                return Result.Failure([PatchDeviceErrors.DeviceNotFound]);

            device = deviceSharing.Device;
        }

        // Check if the user has access to home
        var isOwner = await homeAccessClient
            .GetResponse<HomeAccessResponse>(
                PrepareRequest(device.HomeReferenceId, request.OwnerId, _manageHomeSharingType), cancellationToken);

        if (isOwner.Message.IsFailure)
            return Result.Failure([PatchDeviceErrors.HomeNotFound]);

        if (!isOwner.Message.HasBroker)
            return Result.Failure([PatchDeviceErrors.BrokerNotAssigned]);

        if (!await NameToChange(device, request, cancellationToken))
            return Result.Failure([PatchDeviceErrors.NameAlreadyUsed]);

        IconToChange(device, request.Icon);

        var roomToChangeSuccess = await RoomToChange(device, request, cancellationToken);
        if (!roomToChangeSuccess)
        {
            return Result.Failure([PatchDeviceErrors.RoomNotFound]);
        }

        if (request.Type != device.Tile.Type && request.Type != DeviceTileType.Empty)
        {
            var validationResult = await deviceTileValidator.Validate(request.Type, request.Configuration);

            //TODO: Error hadnling after reming IReuslt and Error
            if (validationResult.IsFailure)
                return Result.Failure([]);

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
                    return Result.Failure([PatchDeviceErrors.OperationNotFound]);

                if (operation.OperationType != OperationType.BooleanValue)
                    return Result.Failure([PatchDeviceErrors.InvalidOperationType]);

                device.Tile.Operation = operation;
                device.Tile.OperationId = request.OperationId;
                device.Tile.Type = request.Type;
                device.Tile.Configuration = validationResult.Data;
            }
        }

        await commandRepository.UpdateDevice(device, cancellationToken);
        return Result.Success();
    }

    private async Task<bool> RoomToChange(Device device, PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        if (request.RoomId == null || request.RoomId == Guid.Empty)
            return true;

        var hasRoomAccess = await roomAccessClient
            .GetResponse<RoomAccessResponse>(PrepareRoomRequest(device.HomeReferenceId,
                (Guid)request.RoomId!, request.OwnerId), cancellationToken);

        if (hasRoomAccess.Message.IsSuccess)
        {
            device.RoomReferenceId = request.RoomId;
            return true;
        }

        return false;
    }

    private async Task<bool> NameToChange(Device device, PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        if (device.Name == request.Name)
            return true;

        if (string.IsNullOrEmpty(request.Name))
            return true;

        var deviceWithTheSameName = await queryRepository
            .GetDeviceByName(request.OwnerId, device.HomeReferenceId, request.Name, cancellationToken);

        if (deviceWithTheSameName != null)
            return false;

        device.Name = request.Name;
        return true;

    }

    private static void IconToChange(Device device, string icon)
    {
        if (device.Icon != icon && !string.IsNullOrEmpty(icon))
            device.Icon = icon;
    }

    private static HomeAccessRequest PrepareRequest(Guid homeId, Guid userId, string sharingType) => new()
    {
        HomeId = homeId,
        UserId = userId,
        SharingType = sharingType
    };

    private static RoomAccessRequest PrepareRoomRequest(Guid homeId, Guid roomId, Guid userId) => new()
    {
        HomeId = homeId,
        RoomId = roomId,
        UserId = userId
    };
}