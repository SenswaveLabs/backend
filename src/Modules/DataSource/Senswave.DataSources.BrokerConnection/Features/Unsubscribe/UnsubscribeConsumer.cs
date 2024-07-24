using MassTransit;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Notifications;

namespace Senswave.DataSources.BrokerConnection.Features.Unsubscribe;

public class UnsubscribeConsumer(IClientService clientService) : IConsumer<UnsubscribeNotifications>
{
    public async Task Consume(ConsumeContext<UnsubscribeNotifications> context)
    {
        await clientService.UnsubscribeTopicFromClient(context.Message.BrokerId, context.Message.Topic, context.CancellationToken);
    }
}
