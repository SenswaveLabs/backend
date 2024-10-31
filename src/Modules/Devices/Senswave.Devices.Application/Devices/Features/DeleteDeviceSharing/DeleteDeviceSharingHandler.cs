using Senswave.Devices.Domain.Devices.Repositories;

namespace Senswave.Devices.Application.Devices.Features.DeleteDeviceSharing;

public class DeleteDeviceSharingHandler(
    IDeviceSharingRepository sharingRepository) 
    : ICommandHandler<DeleteDeviceSharingCommand>
{
    public async Task<IResult> Handle(DeleteDeviceSharingCommand request, CancellationToken cancellationToken)
    {
        var deviceSharing = await sharingRepository.GetDeviceSharing(request.DeviceSharingId, cancellationToken);

        if (deviceSharing == null || deviceSharing.Device.OwnerId != request.UserId)
            return Result.Failure([DeleteDeviceSharingErrors.DeviceSharingNotFound]);

        await sharingRepository.DeleteDeviceSharing(deviceSharing, cancellationToken);

        return Result.Success();
    }
}