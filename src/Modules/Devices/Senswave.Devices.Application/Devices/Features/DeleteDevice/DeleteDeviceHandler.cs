using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Features.DeleteDevice;

public class DeleteDeviceHandler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository) : ICommandHandler<DeleteDeviceCommand>
{
    public async Task<Result> Handle(DeleteDeviceCommand request, CancellationToken cancellationToken)
    {
        var accessResult = await accessService.IsOwner(request.OwnerId, request.DeviceId, cancellationToken);

        if (accessResult.IsFailure)
            return Result.Failure(accessResult.Errors);

        var device = await queryRepository.GetWholeDevice(request.OwnerId, request.DeviceId, cancellationToken);
        
        if (device == null)
            return Result.Failure(DeleteDeviceErrors.DeviceNotFound);
        
        if (device.Operations.Count > 0 || device.Dashboards.Count > 0)
            return Result.Failure(DeleteDeviceErrors.DeviceIsFull);

        var result = await commandRepository.DeleteDevice(device, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(DeleteDeviceErrors.FailedToRemove, result.Errors);

        return Result.Success();
    }
}