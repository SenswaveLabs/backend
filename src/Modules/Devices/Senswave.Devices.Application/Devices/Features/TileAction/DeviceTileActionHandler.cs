using Microsoft.Extensions.Logging;
using Senswave.Devices.Application.Devices.Features.GetDevice;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Features.TileAction;

public sealed class DeviceTileActionHandler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository repository,
    IDeviceService service,
    IDeviceTileInterpreter interpreter,
    ILogger<DeviceTileActionHandler> logger) : ICommandHandler<DeviceTileActionCommand, DisplayDeviceModel>
{
    public async Task<Result<DisplayDeviceModel>> Handle(DeviceTileActionCommand request, CancellationToken cancellationToken)
    {
        var canAct = await accessService.CanAct(request.UserId, request.DeviceId, cancellationToken);

        if (!canAct)
        {
            logger.LogWarning("[UserId: {UserId}][DeviceId: {DeviceId}] User has no access to device.", request.UserId, request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceTileActionErrors.NoAccess, canAct.Errors);
        }

        var device = await repository.GetDeviceWithTile(request.DeviceId, cancellationToken);

        if (device is null)
            return Result<DisplayDeviceModel>.Failure([DeviceTileActionErrors.DeviceNotFound]);

        if (device.Tile is null || !device.Tile.OperationId.HasValue)
        {
            logger.LogWarning("[Device: {deviceId}] Device has no tile action however tried to act.", request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(DeviceTileActionErrors.DeviceHasNoTile);
        }

        var sendingResult = await service.TileAction(device.Id, device.Tile.OperationId!.Value, request.Value, cancellationToken);

        if (!sendingResult)
        {
            logger.LogWarning("[Device: {deviceId}] Failed to send information to device.", request.DeviceId);
            return Result<DisplayDeviceModel>.Failure(sendingResult.Errors);
        }

        return await interpreter.Interpret(device.Id, cancellationToken);
    }
}
