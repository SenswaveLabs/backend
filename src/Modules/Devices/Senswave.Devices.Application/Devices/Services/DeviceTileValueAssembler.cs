using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Enums;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Operations.Types.Boolean;

namespace Senswave.Devices.Application.Devices.Services;

public class DeviceTileValueAssembler(
    IDevicesQueryRepository devicesQueryRepository,
    ILogger<DeviceTileValueAssembler> logger) : IDeviceTileValueAssembler
{
    #region Errors

    private readonly Error FailedToCaluclateValueToInvokeOperation = Error.Failure("FailedToCaluclateValueToInvokeOperation");

    private readonly Error DeviceWasRemoved = Error.Failure("DeviceWasRemoved");

    #endregion

    public async Task<Result<string>> Assemble(Guid deviceId, string value, CancellationToken cancellationToken)
    {
        try
        {
            var device = await devicesQueryRepository.GetDeviceWithTile(deviceId, cancellationToken);

            if (device is null)
            {
                logger.LogWarning("[Device: {deviceId}] Device was removed.", deviceId);
                return Result<string>.Failure(DeviceWasRemoved);
            }

            if (device.Tile.Type == DeviceTileType.Switch)
            {
                if (value == BooleanOperation.On || value == BooleanOperation.Off)
                    return Result<string>.Success(value);

                var lastValue = device.Tile.Operation?.OperationValues?
                    .OrderByDescending(x => x.ProcessedAtUtc)?
                    .FirstOrDefault()?.Value ?? "";

                if (BooleanOperation.On == lastValue)
                    return Result<string>.Success(BooleanOperation.Off);

                return Result<string>.Success(BooleanOperation.On);
            }

            return Result<string>.Success(value);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Device: {deviceId}] Failed to calculate device tile value.", deviceId);
            return Result<string>.Failure(FailedToCaluclateValueToInvokeOperation);
        }
    }
}
