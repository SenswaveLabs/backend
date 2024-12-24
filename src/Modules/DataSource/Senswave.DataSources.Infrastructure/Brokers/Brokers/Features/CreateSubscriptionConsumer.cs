using MassTransit;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class CreateSubscriptionConsumer(
    ISubscribtionCommandRepository commandRepository,
    ISubscribtionQueryRepository queryRepository,
    IOptions<BrokerOptions> options,
    IMessageBus messageBus) : IConsumer<CreateSubscriptionRequest>
{
    private static CreateSubscriptionResponse FailedToCreateSubscribtion => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.ServerError("SubscribtionNotCreaded", "Failed to create subscription.")
    };

    private static CreateSubscriptionResponse TooManySubscribtions => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = Error.Failure("TooManySubscribtions", "Failed to create subscription. Too many already created. ")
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
            await context.RespondAsync(FailedToFindBroker);
            return;
        }

        var existingSubscribtion = await queryRepository.GetSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        if (existingSubscribtion is not null)
        {
            await context.RespondAsync(SubscribtionExists(existingSubscribtion.Id));
            return;
        }

        await commandRepository.CreateSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        var createdSubscribtion = await queryRepository.GetSubscribtion(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);

        if (createdSubscribtion is null)
        {
            await context.RespondAsync(FailedToCreateSubscribtion);
            return;
        }

        var message = new SubscribeNotification
        {
            BrokerId = context.Message.BrokerId,
            Topic = context.Message.Topic
        };

        await messageBus.Publish(message);

        await context.RespondAsync(SubscribtionExists(createdSubscribtion!.Id));
    }
}