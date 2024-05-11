using MassTransit;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.ValueObjects;
using Senswave.Integration.Homes.HomeOwner;

namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceHandler(IDeviceCommandRepository commandRepository,
    IDevicesQueryRepository queryRepository,
    IRequestClient<HomeOwnerRequest> homeOwnerClient)
    : ICommandHandler<PostDeviceCommand, Device>
{
    public async Task<IResult<Device>> Handle(PostDeviceCommand request, CancellationToken cancellationToken)
    {
        // Check if the user have access to home
        var isOwner = await homeOwnerClient
            .GetResponse<HomeOwnerResponse>(PrepareRequest(request.HomeId, request.UserId), cancellationToken);
        
        if (!isOwner.Message.HomeBelongsToOwner)
        {
            return Result<Device>.Failure([PostDeviceError.HomeNotFound]);
        }

        if (isOwner.Message.BrokerId == Guid.Empty)
        {
            return Result<Device>.Failure([PostDeviceError.BrokerNotAssigned]);
        }
        
        // Check if the device with provided name exists in the database
        var deviceWithTheSameName = await 
            queryRepository.GetDeviceByName(request.UserId, request.HomeId, request.Name, cancellationToken);

        if (deviceWithTheSameName != null)
            return Result<Device>.Failure([PostDeviceError.NameAlreadyUsed]);



        // Creating device
        var device = CreateDevice(request);
        
        // Saving data
        await commandRepository.SaveDevice(device, cancellationToken);

        return Result<Device>.Success(device);
    }

    private static HomeOwnerRequest PrepareRequest(Guid homeId, Guid ownerId)
    {
        return new HomeOwnerRequest
        {
            HomeId = homeId,
            OwnerId = ownerId
        };
    }
    
    private static Device CreateDevice(PostDeviceCommand request)
    {
        return new Device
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
    }

    
    
}