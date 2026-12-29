using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.CanDisplayHome;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class CanDisplayHomeConsumer(
    IHomeQueryRepository queryRepository,
    ILogger<CanDisplayHomeConsumer> logger) : IConsumer<CanDisplayHomeRequest>
{
    public async Task Consume(ConsumeContext<CanDisplayHomeRequest> context)
    {
        try
        {
            var isOwner = await queryRepository.IsHomeOwner(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

            if (isOwner)
            {
                logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User is the owner of the home, can display home.",
                    context.Message.HomeId,
                    context.Message.UserId);
                await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Success());
                return;
            }

            var canDisplay = await queryRepository.CanDisplayHome(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

            if (canDisplay)
            {
                logger.LogInformation("[HomeId: {HomeId}] [UserId: {UserId}] User can display the home.",
                    context.Message.HomeId,
                    context.Message.UserId);
                await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Success());
                return;
            }

            logger.LogWarning("[HomeId: {HomeId}] [UserId: {UserId}] User cannot display the home.",
                context.Message.HomeId,
                context.Message.UserId);
            await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Failure());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HomeId: {HomeId}] [UserId: {UserId}] Error while checking if user can display home.",
                context.Message.HomeId,
                context.Message.UserId);

            await context.RespondAsync<CanDisplayHomeResponse>(BaseInternalResponse.Failure());
        }
    }
}
