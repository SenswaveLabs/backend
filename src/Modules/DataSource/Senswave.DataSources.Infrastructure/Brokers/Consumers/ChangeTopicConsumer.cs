using MassTransit;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.Integration.DataSource.ChangeTopic;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class ChangeTopicConsumer(ISubscribtionRepository repository): IConsumer<ChangeTopicRequest>
{
    public async Task Consume(ConsumeContext<ChangeTopicRequest> context)
    {
        var message = context.Message;

        var oldSubscription = await repository.GetSubscriptionWithBroker(message.OldSubscriptionId, context.CancellationToken);

        if (oldSubscription == null)
            await context.RespondAsync(new ChangeTopicResponse{StatusCode = InternalRequestStatus.Failure });
        
        var subscription = await repository.GetSubscriptionByTopic(oldSubscription!.Broker.Id, 
            message.NewTopic, context.CancellationToken);
        
        // Subscription with this topic does not exists in this broker
        if (subscription == null)
        {
            var newSubscription = new Subscribtion
            {
                Broker = oldSubscription.Broker,
                Topic = message.NewTopic,
                Events = new List<SubscribtionEvent>(),

                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            };

            await repository.AddSubscription(newSubscription, context.CancellationToken);

            subscription = newSubscription;
        }

        await context.RespondAsync(new ChangeTopicResponse
        {
            NewSubsciptionId = subscription.Id,
            StatusCode = InternalRequestStatus.Success
        });
    }
}