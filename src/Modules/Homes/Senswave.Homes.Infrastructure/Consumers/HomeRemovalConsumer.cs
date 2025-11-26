using Microsoft.EntityFrameworkCore;
using Senswave.Integration.Devices.Remove;
using Senswave.Integration.Homes.Remove;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Consumers;

internal class HomeRemovalConsumer(
    HomesContext homesContext,
    ILogger<HomeRemovalConsumer> logger) : IConsumer<HomesRemoveRequest>
{
    public async Task Consume(ConsumeContext<HomesRemoveRequest> context)
    {
        try
        {
            var entities = await homesContext.Homes
                .Where(hr => hr.OwnerId == context.Message.UserId)
                .ToListAsync(context.CancellationToken);

            var sharings = await homesContext.HomeSharings
                .Where(hs => hs.Home.OwnerId == context.Message.UserId)
                .ToListAsync(context.CancellationToken);

            homesContext.Homes.RemoveRange(entities);
            await homesContext.SaveChangesAsync(context.CancellationToken);

            var response = BaseInternalResponse.Success() as HomesRemoveResponse;
            await context.RespondAsync(response!);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[User: {userId}] Error occurred while removing automations.", context.Message.UserId);
            var response = BaseInternalResponse.Failure(Error.ServerError("HomesRemovalServerError", "Failed to remove homes or linked entites. Please try again or remove homes, rooms etc. manually.")) as HomesRemoveResponse;
            await context.RespondAsync(response!);
        }
    }
}
