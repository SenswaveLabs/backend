using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class CreateSubscriptionConsumer(
    ISubscribtionCommandRepository commandRepository,
    ISubscribtionQueryRepository queryRepository,
    IMessageBus messageBus,
    ILogger<CreateSubscriptionConsumer> logger) : IConsumer<CreateSubscriptionRequest>
{
    private static CreateSubscriptionResponse FailedToCreateSubscribtion => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.ServerError("SubscribtionNotCreaded", "Failed to create subscription.")
    };

    private static CreateSubscriptionResponse FailedToFindBroker => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.")
    };

    private static CreateSubscriptionResponse SubscribtionExists(Guid subscribtionId) => new()
    {
        StatusCode = InternalRequestStatus.Success,
        SubscriptionId = subscribtionId
    };

    public async Task Consume(ConsumeContext<CreateSubscriptionRequest> context)
    {
        var brokerExists = await queryRepository.BrokerExists(context.Message.BrokerId, context.CancellationToken);

        if (!brokerExists)
        {
            logger.LogWarning("[Broker: {brokerId}] Failed to find broker for subscription creation.", context.Message.BrokerId);
            await context.RespondAsync(FailedToFindBroker);
            return;
        }

        var existingSubscribtion = await queryRepository.GetSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        if (existingSubscribtion is not null)
        {
            logger.LogInformation("[Broker: {brokerId}] Subscription already exists for topic: {topic}.", context.Message.BrokerId, context.Message.Topic);
            await context.RespondAsync(SubscribtionExists(existingSubscribtion.Id));
            return;
        }

        await commandRepository.CreateSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        var createdSubscribtion = await queryRepository.GetSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        if (createdSubscribtion is null)
        {
            logger.LogError("[Broker: {brokerId}] Failed to create subscription for topic: {topic}.", context.Message.BrokerId, context.Message.Topic);
            await context.RespondAsync(FailedToCreateSubscribtion);
            return;
        }

        var message = new SubscribeNotification
        {
            BrokerId = context.Message.BrokerId,
            Topic = context.Message.Topic
        };

        await messageBus.Publish(message);

        logger.LogInformation("[Broker: {brokerId}] Created subscription for topic: {topic}.", context.Message.BrokerId, context.Message.Topic);
        await context.RespondAsync(SubscribtionExists(createdSubscribtion!.Id));
    }
}