using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Integration.Homes.HomeAccess;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceHandler(IDeviceCommandRepository commandRepository,
    IDevicesQueryRepository queryRepository,
    IRequestClient<HomeAccessRequest> homeAccessClient,
    IRequestClient<RoomAccessRequest> roomAccessClient) : ICommandHandler<PostDeviceCommand, Device>
{

    private static string _manageHomeSharingType = "Manage";
    
    public async Task<IResult<Device>> Handle(PostDeviceCommand request, CancellationToken cancellationToken)
    {
        // Check if the user have access to home
        var isOwner = await homeAccessClient
            .GetResponse<HomeAccessResponse>(PrepareRequest(request.HomeId, request.UserId, _manageHomeSharingType), cancellationToken);

        if (isOwner.Message.IsFailure)
        {
            return Result<Device>.Failure([PostDeviceError.HomeNotFound]);
        }

        if (!isOwner.Message.HasBroker)
        {
            return Result<Device>.Failure([PostDeviceError.BrokerNotAssigned]);
        }

        // Check if the device with provided name exists in the database
        var deviceWithTheSameName = await queryRepository
            .GetDeviceByName(request.UserId, request.HomeId, request.Name, cancellationToken);

        if (deviceWithTheSameName != null)
            return Result<Device>.Failure([PostDeviceError.NameAlreadyUsed]);

        var device = new Device()
        {
            HomeReferenceId = request.HomeId,
            OwnerId = request.UserId,
            Dashboards = [],

            Icon = request.Icon,
            Name = request.Name,

            Tile = new()
            {
                Type = DeviceTileType.None,
            },

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        if (request.RoomId != null && request.RoomId != Guid.Empty)
        {
            // Check if the user have access to room
            var hasRoomAccess = await roomAccessClient
                .GetResponse<RoomAccessResponse>(new()
                {
                    HomeId = request.HomeId,
                    RoomId = request.RoomId.Value,
                    UserId = request.UserId
                }, cancellationToken);

            if (hasRoomAccess.Message.IsSuccess)
                device.RoomReferenceId = request.RoomId;
        }

        // Saving data
        await commandRepository.SaveDevice(device, cancellationToken);

        return Result<Device>.Success(device);
    }

    private static HomeAccessRequest PrepareRequest(Guid homeId, Guid ownerId, string homeSharingType) => new()
    {
        HomeId = homeId,
        UserId = ownerId,
        SharingType = homeSharingType
    };
}