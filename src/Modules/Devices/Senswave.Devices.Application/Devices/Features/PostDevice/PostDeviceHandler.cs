using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Integration.Homes.Access;
using Senswave.Integration.Homes.AccessGranted;
using Senswave.Integration.Homes.RoomAccess;

namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceHandler(IDeviceCommandRepository commandRepository,
    IDevicesQueryRepository queryRepository,
    IRequestClient<HomeAccessRequest> homeAccessClient,
    IRequestClient<RoomAccessRequest> roomAccessClient)
    : ICommandHandler<PostDeviceCommand, Device>
{
    public async Task<IResult<Device>> Handle(PostDeviceCommand request, CancellationToken cancellationToken)
    {
        // Check if the user have access to home
        var isOwner = await homeAccessClient
            .GetResponse<HomeAccessResponse>(PrepareRequest(request.HomeId, request.UserId), cancellationToken);

        if (!isOwner.Message.IsGranted)
        {
            return Result<Device>.Failure([PostDeviceError.HomeNotFound]);
        }

        if (isOwner.Message.HasBroker)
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
            HomeId = request.HomeId,
            OwnerId = request.UserId,
            Dashboards = [],

            View = new DeviceView
            {
                Icon = request.Icon,
                Name = request.Name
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

            if (hasRoomAccess.Message.IsGranted)
                device.RoomId = request.RoomId;
        }

        // Saving data
        await commandRepository.SaveDevice(device, cancellationToken);

        return Result<Device>.Success(device);
    }

    private static HomeAccessRequest PrepareRequest(Guid homeId, Guid ownerId)
        => new()
        {
            HomeId = homeId,
            UserId = ownerId
        };
}