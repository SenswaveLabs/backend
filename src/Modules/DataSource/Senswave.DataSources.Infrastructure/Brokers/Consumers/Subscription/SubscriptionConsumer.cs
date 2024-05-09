using MassTransit;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.ValueObjects;
using Senswave.DataSources.Infrastructure.Brokers.Repositories;
using Senswave.Integration.DataSource.Access;
using Senswave.Integration.DataSource.Subscription;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers.Subscription;

internal class SubscriptionConsumer(IBrokerRepository brokerRepository,
                                    ISubscribtionRepository subscribtionRepository)
                                    : IConsumer<SubscriptionRequest>
{
    public async Task Consume(ConsumeContext<SubscriptionRequest> context)
    {
        var request = context.Message;
        
        // Get the broker
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.OwnerId, context.CancellationToken);

        if (broker == null)
        {
            await context.RespondAsync<SubscriptionResponse>(new SubscriptionResponse());
            return;
        }
        
        // Create Subscription to that broker
        var subscription = new Subscribtion
        {
            Broker = broker,
            Topic = request.Topic,
            Events = new List<SubscribtionEvent>(),

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        
        // Save the subscription in the db (by adding it to subscription list)
        broker.Subscribtions.Add(subscription);
        await brokerRepository.UpdateBrokerAndSave(broker, context.CancellationToken);

        var response = new SubscriptionResponse
        {
            SubscriptionId = subscription.Id,
            IsCorrect = true
        };

        await context.RespondAsync<SubscriptionResponse>(response);

    }
}