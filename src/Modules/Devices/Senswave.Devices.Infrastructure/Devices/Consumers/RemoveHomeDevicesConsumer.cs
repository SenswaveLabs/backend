using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Integration.Devices.RemoveHomeDevices;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Devices.Consumers;

internal sealed class RemoveHomeDevicesConsumer(
    IDeviceQueryRepository queryRepository,
    IDeviceCommandRepository commandRepository,
    ILogger<RemoveHomeDevicesConsumer> logger) : IConsumer<RemoveHomeDevicesRequest>
{
    public async Task Consume(ConsumeContext<RemoveHomeDevicesRequest> context)
    {
        var homeId = context.Message.HomeId;
        var deviceIds = await queryRepository.GetDevicesByHome(homeId, context.CancellationToken);

        // One device at a time: when the time of the request runs out, the next delete has less to do.
        foreach (var deviceId in deviceIds)
        {
            var deviceResult = await commandRepository.DeleteDevice(deviceId, context.CancellationToken);

            if (deviceResult.IsFailure)
            {
                await context.RespondAsync<RemoveHomeDevicesResponse>(BaseInternalResponse.Failure(deviceResult.Errors[0]));
                return;
            }
        }

        var result = await commandRepository.DeleteHomeReferences(homeId, context.CancellationToken);

        if (result.IsFailure)
        {
            await context.RespondAsync<RemoveHomeDevicesResponse>(BaseInternalResponse.Failure(result.Errors[0]));
            return;
        }

        logger.LogInformation("[HomeId: {HomeId}] [Count: {Count}] Deleted devices of the home.", homeId, deviceIds.Count);

        await context.RespondAsync<RemoveHomeDevicesResponse>(BaseInternalResponse.Success());
    }
}
