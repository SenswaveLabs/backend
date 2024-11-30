using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.Home;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeConsumer(
    IHomesQueryRepository repository) : IConsumer<HomeRequest>
{
    public async Task Consume(ConsumeContext<HomeRequest> context)
    {
        var home = await repository.GetHome(context.Message.UserId, context.Message.HomeId, context.CancellationToken);

        if (home == null)
        {
            await context.RespondAsync<HomeResponse>(HomeResponse.Failure());
            return;
        }

        var response = new HomeResponse
        {
            StatusCode = InternalRequestStatus.Success,
            DataSourceId = home.DataSourceId
        };

        await context.RespondAsync(response);
    }
}
