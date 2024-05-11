using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeOwner;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

public class HomeOwnerConsumer(IHomeRepository repository) : IConsumer<HomeOwnerRequest>
{
    public async Task Consume(ConsumeContext<HomeOwnerRequest> context)
    {
        var request = context.Message;
        var home = await repository.GetHome(request.OwnerId, request.HomeId, context.CancellationToken);

        var response = new HomeOwnerResponse
        {
            HomeBelongsToOwner = home != null,
            BrokerId = home?.DefaultBrokerId ?? Guid.Empty
        };

        await context.RespondAsync(response);
    }
}