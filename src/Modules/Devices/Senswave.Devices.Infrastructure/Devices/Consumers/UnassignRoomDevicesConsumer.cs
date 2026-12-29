using Microsoft.EntityFrameworkCore;
using Senswave.Integration.Devices.UnassignRoomDevices;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Devices.Consumers;

public class UnassignRoomDevicesConsumer(
    DevicesContext devicesContext,
    ILogger<UnassignRoomDevicesConsumer> logger) : IConsumer<UnassignRoomDevicesRequest>
{
    public async Task Consume(ConsumeContext<UnassignRoomDevicesRequest> context)
    {
        try
        {
            var devices = await devicesContext.Devices
                .Where(x => x.RoomReferenceId == context.Message.RoomId && x.HomeReference.HomeId == context.Message.HomeId)
                .ToListAsync(context.CancellationToken);

            if (devices.Count > 0)
            {
                foreach (var device in devices)
                {
                    device.RoomReferenceId = null;
                }

                await devicesContext.SaveChangesAsync(context.CancellationToken);
            }

            logger.LogInformation(
                "[HomeId: {HomeId}] [RoomId: {RoomId}] [Count: {Count}] Unassigned devices from room.",
                context.Message.HomeId, context.Message.RoomId, devices.Count);

            var successResponse = BaseInternalResponse.Success();
            await context.RespondAsync(new UnassignRoomDevicesResponse
            {
                StatusCode = successResponse.StatusCode,
                Error = successResponse.Error
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "[HomeId: {HomeId}] [RoomId: {RoomId}] Failed to unassign devices from room.",
                context.Message.HomeId, context.Message.RoomId);

            var failureResponse = BaseInternalResponse.Failure(
                Error.ServerError("UnassignRoomDevicesServerError", "Failed to unassign devices from room."));
            await context.RespondAsync(new UnassignRoomDevicesResponse
            {
                StatusCode = failureResponse.StatusCode,
                Error = failureResponse.Error
            });
        }
    }
}
