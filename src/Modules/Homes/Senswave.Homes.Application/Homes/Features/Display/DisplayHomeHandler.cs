using MassTransit;
using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.DataSource.State;

namespace Senswave.Homes.Application.Homes.Features.Display;

public sealed class DisplayHomeHandler(
    IRequestClient<DataSourceStateRequest> client,
    IHomesQueryRepository repository,
    ILogger<DisplayHomeHandler> logger) : IQueryHandler<DisplayHomeQuery, DisplayHome>
{
    public async Task<Result<DisplayHome>> Handle(DisplayHomeQuery request, CancellationToken cancellationToken)
    {
        //TODO: Add weather for home

        var home = await repository.GetHome(request.UserId, request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogInformation("[UserId: {userId}][HomeId: {homeId}] Home not found for user.", request.UserId, request.HomeId);
            return Result<DisplayHome>.Failure(DisplayHomeErrors.HomeNotFound);
        }

        if (!home.DataSourceId.HasValue)
        {
            return Result<DisplayHome>.Success(new DisplayHome());
        }

        var internalRequest = new DataSourceStateRequest
        {
            DataSourceReferenceId = home.DataSourceId.Value
        };

        var homeStateResult = await client.GetResponse<DataSourceStateResponse>(internalRequest);

        if (homeStateResult.Message.IsFailure)
        {
            logger.LogError("[UserId: {userId}][HomeId: {homeId}] Failed to get home state.", request.UserId, request.HomeId);
            return Result<DisplayHome>.Failure(DisplayHomeErrors.FailedToGetHomeState);

        }

        var homeState = new DisplayHome
        {
            DataSource = new DataSourceState()
            {
                Id = home.DataSourceId.Value,
                Name = homeStateResult.Message.Name,
                State = homeStateResult.Message.State
            }
        };

        return Result<DisplayHome>.Success(homeState);
    }
}
