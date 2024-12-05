using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class CanDisplayHomeConsumer(
    IHomesQueryRepository queryRepository,
    ILogger<CanManageHomeConsumer> logger) : IConsumer<CanDisplayHomeRequest>
{
    public async Task Consume(ConsumeContext<CanDisplayHomeRequest> context)
    {
        try
        {
            var isOwner = await queryRepository.IsHomeOwner(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

            if (isOwner)
            {
                await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Success());
                return;
            }

            var canDisplay = await queryRepository.CanDisplayHome(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

            if (canDisplay) 
            {
                await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Success());
                return;
            }

            await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Failure());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {homeId}][Device: {deviceId}] Error while checking if user can manage home.", 
                context.Message.HomeId,
                context.Message.UserId);

            await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Failure());
        }
    }
}
