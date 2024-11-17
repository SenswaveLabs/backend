using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerAccess;

namespace Senswave.DataSources.Infrastructure.Brokers.Brokers.Features;

public class BrokerAccessConsumer(IBrokerRepository repository) : IConsumer<BrokerAccessRequest>
{
    private static BrokerAccessResponse BrokerNotFound => new()
    {
        StatusCode = Integration.Shared.InternalRequestStatus.Failure,
        Error = Error.Failure("BrokerNotFound", "Failed to find broker by subscription id.")
    };

    private static BrokerAccessResponse AccessGranted => new()
    {
        StatusCode = Integration.Shared.InternalRequestStatus.Success
    };

    public async Task Consume(ConsumeContext<BrokerAccessRequest> context)
    {
        var broker = await repository
            .GetBroker(context.Message.BrokerId, context.Message.UserId, context.CancellationToken);

        if (broker is null)
        {
            await context.RespondAsync(BrokerNotFound);
            return;
        }

        await context.RespondAsync(AccessGranted);
    }
}
