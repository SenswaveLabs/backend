using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.DeleteAllSubscribtions;
using Senswave.Integration.DataSource.Events;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

internal sealed class DeleteAllSubscribtionsConsumer(
    TimeProvider timeProvider,
    ISubscribtionCommandRepository repository,
    ISubscribtionQueryRepository queryRepository,
    IBrokerQueryRepository brokerQueryRepository,
    IPublishMessageBus messageBus,
    ILogger<DeleteAllSubscribtionsConsumer> logger) : IConsumer<DeleteAllSubscribtionsRequest>
{
    public async Task Consume(ConsumeContext<DeleteAllSubscribtionsRequest> context)
    {
        var subscriptionsCount = await queryRepository.CountSubscribtions(
            context.Message.DataSourceId,
            context.CancellationToken);
        var removeResult = await repository.DeleteAllSubscribtions(context.Message.DataSourceId, context.CancellationToken);

        var response = BaseInternalResponse.Success();

        if (removeResult.IsFailure)
        {
            var error = removeResult?.Errors[0] ?? Error.Failure("UnexpectedDeleteSubscribtionsError", "An unexpected error occurred while deleting subscriptions.");
            logger.LogError("[DataSourceId: {DataSourceId}] [Error: {Error}] Failed to delete all subscriptions.", context.Message.DataSourceId, error);
            response = BaseInternalResponse.Failure(error);
        }
        else
        {
            logger.LogInformation("[DataSourceId: {DataSourceId}] Deleted all subscriptions.", context.Message.DataSourceId);

            var broker = await brokerQueryRepository.GetBroker(context.Message.DataSourceId, context.CancellationToken);
            if (broker is not null && subscriptionsCount > 0)
            {
                await messageBus.Publish(new DataSourceChangedEvent
                {
                    OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
                    DataSourceId = context.Message.DataSourceId,
                    OwnerId = broker.OwnerId,
                    Resource = DataSourceChangeResource.Subscriptions,
                    Change = DataSourceChangeKind.Reset,
                }, context.CancellationToken);
            }
        }

        await context.RespondAsync<DeleteAllSubscribtionsResponse>(response);
    }
}
