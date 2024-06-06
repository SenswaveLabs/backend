using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.Integration.DataSource.Subscription;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class CreateSubscriptionConsumer(
    IBrokerRepository brokerRepository,
    IConnectionClientService connectionService)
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
            Events = [],
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Save the subscription in the db (by adding it to subscription list)
        broker.Subscribtions.Add(subscription);
        await brokerRepository.UpdateBrokerAndSave(broker, context.CancellationToken);

        var remoteConnection = connectionService.GetConnection(broker.Id);

        if (remoteConnection.IsSuccess)
        {
            await remoteConnection.Data.Subscribe(subscription.Id, subscription.Topic);
        }

        await context.RespondAsync(SubscribtionExists(subscription.Id));
    }
}