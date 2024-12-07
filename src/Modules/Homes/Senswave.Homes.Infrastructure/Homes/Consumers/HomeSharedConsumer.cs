using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeShared;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeSharedConsumer(
    IHomeQueryRepository repository) : IConsumer<HomeSharedRequest>
{
    public async Task Consume(ConsumeContext<HomeSharedRequest> context)
    {
        var isHomeShared = await repository.IsHomeShared(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

        var response = BaseInternalResponse.Failure();

        if (isHomeShared)
            response = BaseInternalResponse.Success();

        await context.RespondAsync<HomeSharedResponse>(response);
    }
}
