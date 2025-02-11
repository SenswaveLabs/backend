using MassTransit;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.SubscribtionTopic;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class GetSubscribtionTopicConsumer(ISubscribtionQueryRepository repository) : IConsumer<SubscribtionTopicRequest>
{
    public async Task Consume(ConsumeContext<SubscribtionTopicRequest> context)
    {
        var subscription = await repository.GetSubscription(context.Message.SubscriptionId, context.CancellationToken);

        if (subscription is null)
        {
            await context.RespondAsync<SubscribtionTopicResponse>(BaseInternalResponse.Failure());
            return;
        }

        var response = new SubscribtionTopicResponse
        {
            Topic = subscription.Topic,
            StatusCode = InternalRequestStatus.Success
        };

        await context.RespondAsync(response);
    }
}