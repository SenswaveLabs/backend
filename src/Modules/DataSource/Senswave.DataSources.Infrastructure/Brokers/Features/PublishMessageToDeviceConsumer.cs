using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.DataTransfer.PublishMessage;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;
using System.Text.Json.Nodes;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Enums;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

namespace Senswave.DataSources.Infrastructure.Brokers.Features;

public class PublishMessageToDeviceConsumer(
    ISubscribtionRepository repository,
    ISessionRepository sessionRepository,
    IRequestClient<PublishMessageRequest> requestClient,
    ILogger<PublishMessageToDeviceConsumer> logger) : IConsumer<PublishMessageToDeviceRequest>
{
    public async Task Consume(ConsumeContext<PublishMessageToDeviceRequest> context)
    {
        try
        {
            var subscribtion = await repository.GetSubscriptionWithBroker(context.Message.DataSourceReferenceId, context.CancellationToken);

            if (subscribtion is null)
            {
                logger.LogDebug("[Subscribtion: {subscriptionId}] Failed to find broker for subscription.", context.Message.DataSourceReferenceId);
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
                logger.LogError("[Subscribtion: {subscriptionId}] Failed to publish message to broker for subscription.", context.Message.DataSourceReferenceId);
                response = FailedToSendMessage;
            }

            await sessionRepository.CreateLogForCurrentBrokerSession(subscribtion.Broker.Id, CreateLog(publishResponse.Message.IsFailure, subscribtion.Topic), context.CancellationToken);

            await context.RespondAsync(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Subscribtion: {subscriptionId}] Failed to send message to device.", context.Message.DataSourceReferenceId);
            await context.RespondAsync(FailedToSendMessage);
        }
    }

    #region Privates
    private static Log CreateLog(bool isSuccess, string topic)
    {
        var jsonObject = new JsonObject()
        {
            ["Topic"] = topic
        };


        return new()
        {
            Type = isSuccess ? SessionEventType.MessagePublished : SessionEventType.FailedToPublishMessage,

            Data = jsonObject.ToJsonString(),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
        };
    }

    #endregion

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
}
