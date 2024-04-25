using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Services;
using Senswave.Integration.Devices.Events;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

internal class SendMesssageToDeviceConsumer(IEventConsumerRepository repository, 
    IBrokerConnectionService connectionService,
    ILogger<SendMessageToDevice> logger) : IConsumer<SendMessageToDevice>
{
    public async Task Consume(ConsumeContext<SendMessageToDevice> context)
    {

        var broker = await repository.GetBrokerBySubscribtionId(context.Message.SubscribtionId, context.CancellationToken);

        if (broker is null)
        {
            logger.LogWarning("Broker not found by ref: {id}", context.Message.SubscribtionId);
            return;
        }

        var connectionResult = connectionService.GetConnection(broker.Id);

        if (connectionResult.IsFailure)
        {
            logger.LogWarning("Broker connection not found by ref: {id}", context.Message.SubscribtionId);
            //TODO: Restart connection ??
            return;
        }

        await connectionResult.Data.Publish(context.Message.SubscribtionId, context.Message.Payload);
    }
}
