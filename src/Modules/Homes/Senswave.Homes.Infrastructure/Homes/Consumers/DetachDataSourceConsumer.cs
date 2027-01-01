using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.DetachDataSource;
using Senswave.Integration.Homes.Events;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class DetachDataSourceConsumer(
    TimeProvider timeProvider,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository commandRepository,
    IPublishMessageBus messageBus,
    ILogger<DetachDataSourceConsumer> logger) : IConsumer<DetachDataSourceRequest>
{
    public async Task Consume(ConsumeContext<DetachDataSourceRequest> context)
    {
        var dataSourceId = context.Message.DataSourceId;
        var homeId = await queryRepository.GetHomeIdByDataSource(dataSourceId, context.CancellationToken);

        if (homeId is null)
        {
            await context.RespondAsync<DetachDataSourceResponse>(BaseInternalResponse.Success());
            return;
        }

        var home = await commandRepository.GetHome(homeId.Value, context.CancellationToken);

        // The home can be deleted or get another data source between the two reads.
        if (home?.DataSourceReference?.DataSourceId != dataSourceId)
        {
            await context.RespondAsync<DetachDataSourceResponse>(BaseInternalResponse.Success());
            return;
        }

        var result = await commandRepository.DeleteDataSourceFromHome(home, context.CancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[HomeId: {HomeId}] [BrokerId: {BrokerId}] Failed to detach data source from home.", homeId, dataSourceId);
            await context.RespondAsync<DetachDataSourceResponse>(BaseInternalResponse.Failure(result.Errors[0]));
            return;
        }

        await messageBus.Publish(new HomeDataSourceTopologyChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = homeId.Value,
            PreviousDataSourceId = dataSourceId,
            Change = HomeChangeKind.Deleted
        }, context.CancellationToken);

        logger.LogInformation("[HomeId: {HomeId}] [BrokerId: {BrokerId}] Data source detached from home.", homeId, dataSourceId);

        await context.RespondAsync<DetachDataSourceResponse>(BaseInternalResponse.Success());
    }
}
