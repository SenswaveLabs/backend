using MassTransit;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerAccess;
using Senswave.Integration.Shared;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class BrokerAccessConsumer(
    IBrokerCommandRepository repository, 
    ILogger<BrokerAccessConsumer> logger) : IConsumer<BrokerAccessRequest>
{
    private static Error BrokerNotFound => Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.");

    public async Task Consume(ConsumeContext<BrokerAccessRequest> context)
    {
        try
        {
            var broker = await repository.GetBroker(context.Message.BrokerId, context.Message.UserId, context.CancellationToken);

            if (broker is null)
            {
                await context.RespondAsync<BrokerAccessResponse>(BaseInternalResponse.Failure(BrokerNotFound));
                return;
            }

            await context.RespondAsync<BrokerAccessResponse>(BaseInternalResponse.Success());
        }
        catch (Exception ex) 
        {
            logger.LogError(ex, "[Broker: {brokerId}] Failed to find broker", context.Message.BrokerId);
            await context.RespondAsync<BrokerAccessResponse>(BaseInternalResponse.Failure(BrokerNotFound));
        }
    }
}
