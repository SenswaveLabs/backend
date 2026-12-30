using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeByDataSource;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeByDataSourceConsumer(IHomeQueryRepository repository) : IConsumer<HomeByDataSourceRequest>
{
    public async Task Consume(ConsumeContext<HomeByDataSourceRequest> context)
    {
        var homeId = await repository.GetHomeIdByDataSource(context.Message.DataSourceId, context.CancellationToken);

        await context.RespondAsync(new HomeByDataSourceResponse { HomeId = homeId });
    }
}
