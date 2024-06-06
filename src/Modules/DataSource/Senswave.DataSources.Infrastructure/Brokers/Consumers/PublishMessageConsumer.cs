using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.Integration.Messaging.ToDevice;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class PublishMessageConsumer(IEventConsumerRepository repository, 
    IConnectionClientService connectionService,
    ILogger<PublishMessageRequest> logger) : IConsumer<PublishMessageRequest>
{
    private static PublishMessageResponse FailedToFindBroker => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.")
    };

    private static PublishMessageResponse BrokerConnectionNotStarted => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerConnectionNotStarted", "Connection to the broker is not started.")
    };

    private static PublishMessageResponse FailedToSendMessage => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("FailedToSendMessage", "Failed to send message to the device.")
    };

private static PublishMessageResponse MessagePublished => new()
    {
        StatusCode = InternalRequestStatus.Success,
    };

    public async Task Consume(ConsumeContext<PublishMessageRequest> context)
    {
        try
        {
            var broker = await repository
                .GetBrokerBySubscribtionId(context.Message.DataSourceReferenceId, context.CancellationToken);

            if (broker is null)
            {
                logger.LogDebug("Failed to find broker for subscription: {SubscriptionId}", context.Message.DataSourceReferenceId);
                await context.RespondAsync(FailedToFindBroker);
                return;
            }

            var connectionResult = connectionService.GetConnection(broker.Id);

            if (connectionResult.IsFailure)
            {
                logger.LogDebug("Failed to find broker for subscription: {SubscriptionId}", context.Message.DataSourceReferenceId);
                await context.RespondAsync(BrokerConnectionNotStarted);
                return;
            }

            await connectionResult.Data.Publish(context.Message.DataSourceReferenceId, context.Message.Payload);
            await context.RespondAsync(MessagePublished);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send message to device.");
            await context.RespondAsync(FailedToSendMessage);
        }
    }
}
