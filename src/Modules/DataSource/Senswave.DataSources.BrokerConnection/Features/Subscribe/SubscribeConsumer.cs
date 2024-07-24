using MassTransit;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;

namespace Senswave.DataSources.BrokerConnection.Features.Subscribe;

public class SubscribeConsumer(IClientService clientService) : IConsumer<SubscribeNotification>
{
    public async Task Consume(ConsumeContext<SubscribeNotification> context)
    {
        await clientService.UnsubscribeTopicFromClient(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);
    }
}
