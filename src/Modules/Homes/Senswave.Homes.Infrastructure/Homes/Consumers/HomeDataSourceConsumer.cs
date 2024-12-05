using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Homes.HomeDataSource;
using Senswave.Integration.Shared;

namespace Senswave.Homes.Infrastructure.Homes.Consumers;

internal sealed class HomeDataSourceConsumer(IHomesQueryRepository repository) : IConsumer<HomeDataSourceRequest>
{
    public async Task Consume(ConsumeContext<HomeDataSourceRequest> context)
    {
        var home = await repository.GetHome(context.Message.HomeId, context.CancellationToken);

        if (home is null)
        {
            var response = new HomeDataSourceResponse
            {
                StatusCode = InternalRequestStatus.Failure,
                Error = Error.NotFound("HomeNotFound")
            };

            await context.RespondAsync(response);
            return;
        }

        if (!home.DataSourceId.HasValue || home.DataSourceId == default)
        {
            var response = new HomeDataSourceResponse
            {
                StatusCode = InternalRequestStatus.Failure,
                Error = Error.Conflict("DataSourceNotSet")
            };

            await context.RespondAsync(response);
            return;
        }

        var successResponse = new HomeDataSourceResponse
        {
            DataSourceId = home.DataSourceId.Value,
            StatusCode = InternalRequestStatus.Success
        };

        await context.RespondAsync(successResponse);
    }
}