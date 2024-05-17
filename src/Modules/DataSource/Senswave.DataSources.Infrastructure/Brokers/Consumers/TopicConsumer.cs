using MassTransit;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.Topic;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class TopicConsumer(ISubscribtionRepository repository): IConsumer<SubscribtionTopicRequest>
{
    public async Task Consume(ConsumeContext<SubscribtionTopicRequest> context)
    {
        var subscription = await repository.GetSubscription(context.Message.SubscriptionId, context.CancellationToken);

        var response = new SubscribtionTopicResponse();
        
        if (subscription == null)
        {
            response.MessageStatusCode = InternalRequestStatus.Failure;
            await context.RespondAsync(response);
            return;
        }

        response.Topic = subscription.Topic;
        response.MessageStatusCode = InternalRequestStatus.Success;

        await context.RespondAsync(response);
    }
}