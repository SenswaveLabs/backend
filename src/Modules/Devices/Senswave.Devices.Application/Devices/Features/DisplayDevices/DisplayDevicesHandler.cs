using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Devices.Features.DisplayDevices;

public sealed class DisplayDevicesHandler(
    IDeviceAccessService accessService,
    IDeviceQueryRepository devicesQueryRepository,
    IDeviceService interpreter,
    ILogger<DisplayDevicesHandler> logger) : IQueryHandler<DisplayDevicesQuery, List<DisplayDeviceModel>>
{
    public async Task<Result<List<DisplayDeviceModel>>> Handle(DisplayDevicesQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayHome(request.UserId, request.HomeReferenceId, cancellationToken);

        if (!canDisplay)
        {
            logger.LogWarning("[HomeId: {HomeId}] User cannot get devices for home.",
                request.HomeReferenceId);

            return Result<List<DisplayDeviceModel>>.Failure(canDisplay.Errors);
        }

        List<Device> devices;

        if (request.Page != int.MaxValue && request.Size != int.MaxValue && request.Page > 0 && request.Size > 0)
        {
            devices = await devicesQueryRepository
                .GetDevices(request.HomeReferenceId, request.Page, request.Size, cancellationToken);
        }
        else
        {
            devices = await devicesQueryRepository
                .GetDevices(request.HomeReferenceId, cancellationToken);
        }


        if (devices.Count == 0)
        {
            logger.LogWarning("[HomeId: {HomeId}] No devices found.",
                request.HomeReferenceId);

            return Result<List<DisplayDeviceModel>>.Failure(DisplayDevicesErrors.DevicesNotFound);
        }

        var interpreted = new List<DisplayDeviceModel>();

        foreach (var device in devices)
        {
            var result = await interpreter.Interpret(device);

            if (result.IsSuccess)
            {
                interpreted.Add(result.Data);
            }
            else
            {
                logger.LogError("[HomeId: {HomeId}] [DeviceId: {DeviceId}] [Errors: {Errors}] Failed to interpret device.",
                    request.HomeReferenceId,
                    device.Id,
                    result.Errors);
            }
        }

        logger.LogInformation("[HomeId: {HomeId}] [Count: {Count}] Successfully retrieved devices.",
            request.HomeReferenceId,
            interpreted.Count);
        return Result<List<DisplayDeviceModel>>.Success(interpreted);
    }
}
