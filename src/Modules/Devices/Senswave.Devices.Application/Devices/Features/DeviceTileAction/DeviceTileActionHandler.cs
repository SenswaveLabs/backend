using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Services;

namespace Senswave.Devices.Application.Devices.Features.DeviceTileAction;

public sealed class DeviceTileActionHandler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository repository,
    IActionService actionService,
    IDeviceService interpreter,
    ILogger<DeviceTileActionHandler> logger) : ICommandHandler<DeviceTileActionCommand, DisplayDeviceModel>
{
    public async Task<Result<DisplayDeviceModel>> Handle(DeviceTileActionCommand request, CancellationToken cancellationToken)
    {
        var canAct = await accessService.CanAct(request.UserId, request.DeviceId, cancellationToken);

        if (!canAct)
        {
            logger.LogError("[UserId: {UserId}][DeviceId: {DeviceId}] User has no access to device.", request.UserId, request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceTileActionErrors.NoAccess, canAct.Errors);
        }

        var device = await repository.GetDeviceWithTile(request.DeviceId, cancellationToken);

        if (device is null)
            return Result<DisplayDeviceModel>.Failure([DeviceTileActionErrors.DeviceNotFound]);

        if (!device.Tile.OperationId.HasValue)
        {
            logger.LogError("[Device: {deviceId}] Device has no tile action however tried to act.", request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceTileActionErrors.DeviceHasNoTile);
        }

#pragma warning disable CS8604 // Possible null reference argument.
        var sendingResult = await actionService.TileAction(device.Id, device.Tile.OperationId!.Value, request.Value, cancellationToken);
#pragma warning restore CS8604 // Possible null reference argument.

        if (!sendingResult)
        {
            logger.LogError("[Device: {deviceId}] Failed to send information to device.", request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(sendingResult.Errors);
        }

        logger.LogInformation("[Device: {deviceId}] Successfully send information to device.", request.DeviceId);
        return await interpreter.Interpret(device.Id, cancellationToken);
    }
}
