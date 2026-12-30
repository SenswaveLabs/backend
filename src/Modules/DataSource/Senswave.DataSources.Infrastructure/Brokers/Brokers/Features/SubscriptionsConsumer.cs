using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.Subscriptions;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

internal sealed class SubscriptionsConsumer(ISubscribtionQueryRepository repository) : IConsumer<SubscriptionsRequest>
{
    public async Task Consume(ConsumeContext<SubscriptionsRequest> context)
    {
        var request = context.Message;
        var totalCount = await repository.CountSubscribtions(request.BrokerId, context.CancellationToken);
        var subscriptions = await repository.GetSubscribtions(
            request.BrokerId,
            (request.Page - 1) * request.Size,
            request.Size,
            context.CancellationToken);

        await context.RespondAsync(new SubscriptionsResponse
        {
            Items = [.. subscriptions.Select(x => new SubscriptionItem { Id = x.Id, Topic = x.Topic })],
            TotalCount = totalCount
        });
    }
}
