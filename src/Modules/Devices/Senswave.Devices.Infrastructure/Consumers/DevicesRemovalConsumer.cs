using Microsoft.EntityFrameworkCore;
using Senswave.Integration.Automations.Remove;
using Senswave.Integration.Devices.Remove;
using Senswave.Integration.Shared;

namespace Senswave.Devices.Infrastructure.Consumers;

public class DevicesRemovalConsumer(
    DevicesContext devicesContext,
    ILogger<DevicesRemovalConsumer> logger) : IConsumer<DevicesRemoveRequest>
{
    public async Task Consume(ConsumeContext<DevicesRemoveRequest> context)
    {
        try
        {
            var entities = await devicesContext.HomeReferences
                .Where(hr => hr.OwnerId == context.Message.UserId)
                .ToListAsync(context.CancellationToken);

            var devices = await devicesContext.Devices
                .Where(x => x.HomeReference.OwnerId == context.Message.UserId)
                .ToListAsync(context.CancellationToken);

            devicesContext.HomeReferences.RemoveRange(entities);
            devicesContext.Devices.RemoveRange(devices);
            await devicesContext.SaveChangesAsync(context.CancellationToken);

            var response = BaseInternalResponse.Success() as DevicesRemoveResponse;
            await context.RespondAsync(response!);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[User: {userId}] Error occurred while removing automations.", context.Message.UserId);
            var response = BaseInternalResponse.Failure(Error.ServerError("DevicesRemovalServerError", "Failed to remove devices or linked entites. Please try again or remove devices, dashboards etc. manually.")) as DevicesRemoveResponse;
            await context.RespondAsync(response!);
        }
    }
}
