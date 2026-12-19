using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerSubscriptions;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

internal sealed class BrokerSubscriptionsConsumer(
    ISubscribtionQueryRepository repository,
    ILogger<BrokerSubscriptionsConsumer> logger) : IConsumer<BrokerSubscriptionsRequest>
{
    public async Task Consume(ConsumeContext<BrokerSubscriptionsRequest> context)
    {
        var subscriptions = await repository.GetBrokerSubscriptions(context.Message.BrokerId, context.CancellationToken);

        var response = new BrokerSubscriptionsResponse
        {
            Subscriptions = [.. subscriptions.Select(x => new BrokerSubscription
            {
                SubscriptionId = x.Id,
                Topic = x.Topic,
                CreatedAtUtc = x.CreatedAtUtc
            })]
        };

        logger.LogInformation("[Broker: {brokerId}] Found {count} subscriptions.", context.Message.BrokerId, response.Subscriptions.Count);
        await context.RespondAsync(response);
    }
}
