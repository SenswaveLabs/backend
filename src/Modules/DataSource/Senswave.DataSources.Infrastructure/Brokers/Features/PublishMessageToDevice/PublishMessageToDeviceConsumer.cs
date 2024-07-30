using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Infrastructure.Brokers.Features.PublishMessage;

// TODO: REFACTOR TESTS
// TODO: Thread safety for removing subs ? concurrentdictionary also i guess?
// TODO: Fix
public class PublishMessageToDeviceConsumer(
    ISubscribtionRepository repository,
    IRequestClient<PublishMessageRequest> requestClient,
    ILogger<PublishMessageToDeviceConsumer> logger) : IConsumer<PublishMessageToDeviceRequest>
{

    #region Messages
    private static PublishMessageToDeviceResponse FailedToFindBroker => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.")
    };

    private static PublishMessageToDeviceResponse FailedToSendMessage => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("FailedToSendMessage", "Failed to send message to the device.")
    };

    private static PublishMessageToDeviceResponse MessagePublished => new()
    {
        StatusCode = InternalRequestStatus.Success,
    };

    #endregion

    public async Task Consume(ConsumeContext<PublishMessageToDeviceRequest> context)
    {
        try
        {
            var subscribtion = await repository.GetSubscriptionWithBroker(context.Message.DataSourceReferenceId, context.CancellationToken);

            if (subscribtion is null)
            {
                logger.LogDebug("Failed to find broker for subscription: {SubscriptionId}", context.Message.DataSourceReferenceId);
                await context.RespondAsync(FailedToFindBroker);
                return;
            }

            var message = new PublishMessageRequest
            {
                BrokerId = subscribtion.Broker.Id,
                Payload = context.Message.Payload,
                Topic = subscribtion.Topic
            };

            var publishResponse = await requestClient.GetResponse<PublishMessageResponse>(message, context.CancellationToken);

            var response = MessagePublished;

            if (publishResponse.Message.IsFailure)
            {
                logger.LogError("Failed to publish message to broker for subscription: {SubscriptionId}.", context.Message.DataSourceReferenceId);
                response = FailedToSendMessage;
            }

            await context.RespondAsync(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send message to device.");
            await context.RespondAsync(FailedToSendMessage);
        }
    }
}
