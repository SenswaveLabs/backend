using MassTransit;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.Shared;
using Senswave.Integration.DataSource.Topic;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class TopicConsumer(ISubscribtionRepository repository): IConsumer<TopicRequest>
{
    public async Task Consume(ConsumeContext<TopicRequest> context)
    {
        var subscription = await repository.GetSubscription(context.Message.SubscriptionId, context.CancellationToken);

        var response = new TopicResponse();
        
        if (subscription == null)
        {
            response.MessageStatusCode = MessageStatusCode.Failure;
            await context.RespondAsync(response);
            return;
        }

        response.Topic = subscription.Topic;
        response.MessageStatusCode = MessageStatusCode.Success;

        await context.RespondAsync(response);
    }
}