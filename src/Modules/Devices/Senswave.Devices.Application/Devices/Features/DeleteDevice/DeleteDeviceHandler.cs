using System.Collections;
using Senswave.Abstractions.Entities;
using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.DeleteDevice;

public class DeleteDeviceHandler(
    IDevicesQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository) : ICommandHandler<DeleteDeviceCommand>
{
    public async Task<IResult> Handle(DeleteDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await queryRepository.GetWholeDevice(request.OwnerId, request.DeviceId, cancellationToken);
        
        // Can not delete not existing device
        if (device == null)
            return Result.Failure([DeleteDeviceErrors.DeviceNotFound]);
        
        // Can not delete device when has got either dashboard or operation 
        if (IsNotEmpty(device.Operations) || IsNotEmpty(device.Dashboards))
            return Result.Failure([DeleteDeviceErrors.DeviceIsFull]);

        await commandRepository.DeleteDevice(device, cancellationToken);

        return Result.Success();
    }

    private bool IsNotEmpty<T>(IList<T> list) => list.Count > 0;
}