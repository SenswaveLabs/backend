using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.BrokerUsedInHome;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class BrokerUsageConsumer(IHomeCommandRepository repository) : IConsumer<BrokerUsageRequest>
{
    public async Task Consume(ConsumeContext<BrokerUsageRequest> context)
    {
        var homesUsingBroker = await repository.CountHomeByDataSourceId(context.Message.BrokerId, context.CancellationToken);

        await context.RespondAsync(new BrokerUsageResponse { UsedInHomes = homesUsingBroker });
    }
}
