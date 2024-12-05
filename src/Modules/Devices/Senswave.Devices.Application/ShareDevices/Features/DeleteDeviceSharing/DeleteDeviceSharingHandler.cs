using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.ShareDevices.Repositories;

namespace Senswave.Devices.Application.ShareDevices.Features.DeleteDeviceSharing;

public class DeleteDeviceSharingHandler(
    IDeviceAccessService accessService,
    IDeviceSharingCommandRepository sharingRepository)
    : ICommandHandler<DeleteDeviceSharingCommand>
{
    public async Task<Result> Handle(DeleteDeviceSharingCommand request, CancellationToken cancellationToken)
    {
        var deviceSharing = await sharingRepository.GetDeviceSharing(request.DeviceSharingId, cancellationToken);

        if (deviceSharing == null || deviceSharing.Device.OwnerId != request.UserId)
            return Result.Failure([DeleteDeviceSharingErrors.DeviceSharingNotFound]);

        var isOwner = await accessService.IsOwner(request.UserId, deviceSharing.DeviceId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var result = await sharingRepository.DeleteDeviceSharing(deviceSharing, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}