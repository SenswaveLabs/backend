using MassTransit;
using Senswave.Abstractions.Messaging.Interfaces;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;
using Senswave.Integration.DataSource.CreateSubscription;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class CreateSubscriptionConsumer(IBrokerRepository brokerRepository,
    IMessageBus messageBus)
    : IConsumer<CreateSubscriptionRequest>
{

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
        var broker = await brokerRepository.GetBrokerWithSubscribtions(context.Message.BrokerId, context.CancellationToken);

        if (broker is null)
        {
            await context.RespondAsync(FailedToFindBroker);
            return;
        }

        var brokerSubscribtion = broker.Subscribtions.FirstOrDefault(x => x.Topic == context.Message.Topic);

        if (brokerSubscribtion is not null)
        {
            await context.RespondAsync(SubscribtionExists(brokerSubscribtion.Id));
            return;
        }

        // Create Subscription to that broker
        var subscription = new Subscribtion
        {
            Broker = broker,
            Topic = context.Message.Topic,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Save the subscription in the db (by adding it to subscription list)
        broker.Subscribtions.Add(subscription);
        await brokerRepository.UpdateBrokerAndSave(broker, context.CancellationToken);

        var message = new SubscribeNotification
        {
            BrokerId = context.Message.BrokerId,
            Topic = context.Message.Topic
        };

        await messageBus.Publish(message);

        await context.RespondAsync(SubscribtionExists(subscription.Id));
    }
}