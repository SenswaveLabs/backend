using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.Home;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeConsumer(IHomeQueryRepository repository) : IConsumer<HomeRequest>
{
    public async Task Consume(ConsumeContext<HomeRequest> context)
    {
        var home = await repository.GetHomeWithSharedUsers(context.Message.HomeId, context.CancellationToken);

        if (home is null)
        {
            await context.RespondAsync<HomeResponse>(BaseInternalResponse.Failure());
            return;
        }

        var response = new HomeResponse
        {
            StatusCode = InternalRequestStatus.Success,
            DataSourceId = home.DataSourceReference?.DataSourceId,
            OwnerId = home.OwnerId,
            AllowedUsers = home.HomeSharing.Select(x => x.UserId).ToList()
        };

        await context.RespondAsync(response);
    }
}
