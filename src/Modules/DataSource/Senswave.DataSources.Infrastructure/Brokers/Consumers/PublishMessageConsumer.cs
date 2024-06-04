using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.DataSources.Domain.Connection.Services;
using Senswave.Integration.Messaging.ToDevice;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

public class PublishMessageConsumer(IEventConsumerRepository repository, 
    IConnectionClientService connectionService,
    ILogger<PublishMessageRequest> logger) : IConsumer<PublishMessageRequest>
{
    public async Task Consume(ConsumeContext<PublishMessageRequest> context)
    {
        //TODO: Optimize this
        try
        {
            var broker = await repository.GetBrokerBySubscribtionId(context.Message.DataSourceReferenceId, context.CancellationToken);

            if (broker is null)
            {
                logger.LogWarning("Broker not found by ref: {id}", context.Message.DataSourceReferenceId);

                await context.RespondAsync(new PublishMessageResponse
                {
                    Published = false,
                    Message = "Failed to send message to device. Server is not working"
                });

                return;
            }

            var connectionResult = connectionService.GetConnection(broker.Id);

            if (connectionResult.IsFailure)
            {
                logger.LogWarning("Broker connection not found by ref: {id}", context.Message.DataSourceReferenceId);

                await context.RespondAsync(new PublishMessageResponse
                {
                    Published = false,
                    Message = "Failed to send message to device. Connection not started."
                });

                return;
            }

            await connectionResult.Data.Publish(context.Message.DataSourceReferenceId, context.Message.Payload);

            await context.RespondAsync(new PublishMessageResponse
            {
                Published = true
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send message to device.");

            await context.RespondAsync(new PublishMessageResponse
            {
                Published = false,
                Message = "Failed to send message to device."
            });
        }
    }
}
