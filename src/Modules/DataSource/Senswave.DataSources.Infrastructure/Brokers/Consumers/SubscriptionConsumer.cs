using MassTransit;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.Integration.DataSource.Shared;
using Senswave.Integration.DataSource.Subscription;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

internal class SubscriptionConsumer(IBrokerRepository brokerRepository,
    IBrokerConnectionService connectionService)
    : IConsumer<SubscriptionRequest>
{
    public async Task Consume(ConsumeContext<SubscriptionRequest> context)
    {
        var request = context.Message;

        // Get the broker
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.OwnerId, context.CancellationToken);

        if (broker == null)
        {
            var incorrect = new SubscriptionResponse()
            {
                MessageStatusCode = MessageStatusCode.Failure
            };
            await context.RespondAsync(incorrect);
            return;
        }

        var brokerSub = broker.Subscribtions.FirstOrDefault(x => x.Topic == request.Topic);

        if (brokerSub is not null)
        {
            await context.RespondAsync(new SubscriptionResponse()
            {
                SubscriptionId = brokerSub.Id,
                MessageStatusCode = MessageStatusCode.Success
            });
            return;
        }

        // Create Subscription to that broker
        var subscription = new Subscribtion
        {
            Broker = broker,
            Topic = request.Topic,
            Events = [],
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Save the subscription in the db (by adding it to subscription list)
        broker.Subscribtions.Add(subscription);
        await brokerRepository.UpdateBrokerAndSave(broker, context.CancellationToken);

        var remoteConnection = connectionService.GetConnection(broker.Id);

        if (remoteConnection.IsFailure)
        {
            //TODO: Restart connection / Start Connection?
        }
        else
        {
            await remoteConnection.Data.Subscribe(subscription.Id, subscription.Topic);
        }

        var response = new SubscriptionResponse
        {
            SubscriptionId = subscription.Id,
            MessageStatusCode = MessageStatusCode.Success
        };

        await context.RespondAsync(response);
    }
}