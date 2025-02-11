using MassTransit;
using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.DataSource.State;

namespace Senswave.Homes.Application.Homes.Features.Display;

public sealed class DisplayHomeHandler(
    IHomeAccessService accessService,
    IRequestClient<DataSourceStateRequest> client,
    IHomeQueryRepository repository,
    ILogger<DisplayHomeHandler> logger) : IQueryHandler<DisplayHomeQuery, DisplayHomeModel>
{
    public async Task<Result<DisplayHomeModel>> Handle(DisplayHomeQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
        {
            logger.LogInformation("[UserId: {userId}][HomeId: {homeId}] User does not have access to display home.", request.UserId, request.HomeId);
            return Result<DisplayHomeModel>.Failure(canDisplay.Errors);
        }

        var home = await repository.GetHome(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogInformation("[UserId: {userId}][HomeId: {homeId}] Home not found for user.", request.UserId, request.HomeId);
            return Result<DisplayHomeModel>.Failure(DisplayHomeErrors.HomeNotFound);
        }

        if (home.DataSourceReference is null)
        {
            return Result<DisplayHomeModel>.Success(new DisplayHomeModel());
        }

        var internalRequest = new DataSourceStateRequest
        {
            DataSourceReferenceId = home.DataSourceReference!.DataSourceId
        };

        var homeStateResult = await client.GetResponse<DataSourceStateResponse>(internalRequest);

        if (homeStateResult.Message.IsFailure)
        {
            logger.LogError("[UserId: {userId}][HomeId: {homeId}] Failed to get home state.", request.UserId, request.HomeId);
            return Result<DisplayHomeModel>.Failure(DisplayHomeErrors.FailedToGetHomeState);
        }

        var homeState = new DisplayHomeModel
        {
            DataSource = new DataSourceStateModel()
            {
                Id = home.DataSourceReference!.DataSourceId,
                Name = homeStateResult.Message.Name,
                State = homeStateResult.Message.State
            }
        };

        return Result<DisplayHomeModel>.Success(homeState);
    }
}
