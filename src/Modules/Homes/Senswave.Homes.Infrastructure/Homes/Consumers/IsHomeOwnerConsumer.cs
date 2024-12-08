using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.IsHomeOwner;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class IsHomeOwnerConsumer(IHomeQueryRepository queryRepository)
    : IConsumer<IsHomeOwnerRequest>
{
    public async Task Consume(ConsumeContext<IsHomeOwnerRequest> context)
    {
        var homeOwnership = await queryRepository.IsHomeOwner(context.Message.UserId, context.Message.HomeId,
            context.CancellationToken);

        var response = new IsHomeOwnerResponse {StatusCode = InternalRequestStatus.Failure};

        if (homeOwnership)
            response.StatusCode = InternalRequestStatus.Success;

        await context.RespondAsync(response);
    }
}