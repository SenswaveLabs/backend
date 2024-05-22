using MassTransit;
using Senswave.Devices.Application.Devices.Features.PostDevice;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.PatchDevice;

public class PatchDeviceHandler(IRequestClient<HomeAccessRequest> homeAccessClient,
                                IDevicesQueryRepository queryRepository,
                                IRequestClient<RoomAccessRequest> roomAccessClient,
                                IDeviceCommandRepository commandRepository)
    : ICommandHandler<PatchDeviceCommand>
{
    public async Task<IResult> Handle(PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        // Check if the device exists in the database
        var device = await queryRepository.GetDevice(request.OwnerId, request.DeviceId, cancellationToken);

        if (device == null)
        {
            return Result.Failure([PatchDeviceErrors.DeviceNotFound]);
        }
        
        // Check if the user has access to home
        var isOwner = await homeAccessClient
            .GetResponse<HomeAccessResponse>(PrepareRequest(request.HomeId, request.OwnerId), cancellationToken);

        if (!isOwner.Message.IsGranted)
        {
            return Result.Failure([PatchDeviceErrors.HomeNotFound]);
        }

        if (!isOwner.Message.HasBroker)
        {
            return Result.Failure([PatchDeviceErrors.BrokerNotAssigned]);
        }

        device.HomeReferenceId = request.HomeId;
        
        if (!await NameToChange(device, request, cancellationToken))
            return Result.Failure([PatchDeviceErrors.NameAlreadyUsed]);


        IconToChange(device, request.Icon);


        if (!await RoomToChange(device, request, cancellationToken))
        {
            return Result.Failure([PatchDeviceErrors.RoomNotFound]);
        }

        
        // Save all Changes
        await commandRepository.UploadChanges(cancellationToken);
        return Result.Success();
    }


    private async Task<bool> RoomToChange(Device device, PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        if (device.HomeReferenceId == request.RoomId)
            return true;
        
        if (request.RoomId == null || request.RoomId == Guid.Empty)
            return true;

        var hasRoomAccess = await roomAccessClient
            .GetResponse<RoomAccessResponse>(PrepareRequest(request.HomeId,
                (Guid)request.RoomId!, request.OwnerId), cancellationToken);

        if (hasRoomAccess.Message.IsGranted)
        {
            device.RoomReferenceId = request.RoomId;
            return true;
        }

        return false;
    }
    
    private async Task<bool> NameToChange(Device device, PatchDeviceCommand request, CancellationToken cancellationToken)
    {
        if (device.View.Name == request.Name)
            return true;

        if (string.IsNullOrEmpty(request.Name))
            return true;
        
        var deviceWithTheSameName = await queryRepository
            .GetDeviceByName(request.OwnerId, request.HomeId, request.Name, cancellationToken);

        if (deviceWithTheSameName != null)
            return false;

        device.View.Name = request.Name;
        return true;
        
    }

    private void IconToChange(Device device, string icon)
    {
        if (device.View.Icon != icon && !string.IsNullOrEmpty(icon))
            device.View.Icon = icon;
    }
    
    private HomeAccessRequest PrepareRequest(Guid homeId, Guid userId)
        => new HomeAccessRequest
        {
            HomeId = homeId,
            UserId = userId
        };

    private RoomAccessRequest PrepareRequest(Guid homeId, Guid roomId, Guid userId)
        => new RoomAccessRequest
        {
            HomeId = homeId,
            RoomId = roomId,
            UserId = userId
        };
}