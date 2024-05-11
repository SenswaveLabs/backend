using MassTransit;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerAccess;

namespace Senswave.DataSources.Infrastructure.Brokers.Consumers;

internal class BrokerAccessConsumer(IBrokerRepository repository) : IConsumer<BrokerAccessRequest>
{
    public async Task Consume(ConsumeContext<BrokerAccessRequest> context)
    {
        var broker = await repository.GetBroker(context.Message.BrokerId, context.Message.UserId, context.CancellationToken);

        if (broker is null)
        {
            await context.RespondAsync(new BrokerAccessResponse { IsGranted = false });
            return;
        }

        await context.RespondAsync(new BrokerAccessResponse { IsGranted = true, OwnerId= broker.OwnerId });

        return;
    }
}
