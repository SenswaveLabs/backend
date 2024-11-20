using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Features.TileAction;

public sealed class DeviceTileActionHandler(
    IDeviceCommandRepository repository,
    IDeviceTileService service,
    ILogger<DeviceTileActionHandler> logger) : ICommandHandler<DeviceTileActionCommand>
{
    public async Task<Result> Handle(DeviceTileActionCommand request, CancellationToken cancellationToken)
    {
        var device = await repository.GetDevice(request.UserId, request.DeviceId, cancellationToken);

        if (device is null)
            return Result.Failure([DeviceTileActionErrors.DeviceNotFound]);

        if (device.Tile is null || !device.Tile.OperationId.HasValue)
        {
            logger.LogWarning("[Device: {deviceId}] Device has no tile action however tried to act.", request.DeviceId);
            return Result.Failure(DeviceTileActionErrors.DeviceHasNoTile);
        }

        var sendingResult = await service.Action(device.Id, device.Tile.OperationId!.Value, request.Value, cancellationToken);

        if (sendingResult)
            return Result.Success();

        return Result.Failure(sendingResult.Errors);
    }
}
