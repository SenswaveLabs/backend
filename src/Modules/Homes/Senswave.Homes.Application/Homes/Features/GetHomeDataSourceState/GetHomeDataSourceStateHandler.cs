using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

public class GetHomeDataSourceStateHandler(
    IHomeAccessService accessService,
    IHomeQueryRepository repository,
    IHomeDataSourceService dataSourceService,
    ILogger<GetHomeDataSourceStateHandler> logger) : IQueryHandler<GetHomeDataSourceStateQuery, DataSourceModel>
{
    private const string UnknownState = "Empty";

    public async Task<Result<DataSourceModel>> Handle(GetHomeDataSourceStateQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result<DataSourceModel>.Failure(canDisplay.Errors);

        var home = await repository.GetHome(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Home not found.", request.UserId, request.HomeId);
            return Result<DataSourceModel>.Failure(GetHomeDataSourceStateErrors.HomeNotFound);
        }

        if (home.DataSourceReference is null)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Home has no data source.", request.UserId, request.HomeId);
            return Result<DataSourceModel>.Failure(GetHomeDataSourceStateErrors.HomeHasNoDataSource);
        }

        var dataSourceId = home.DataSourceReference.DataSourceId;
        var state = await dataSourceService.GetState(dataSourceId, cancellationToken);

        return Result<DataSourceModel>.Success(new DataSourceModel
        {
            Id = dataSourceId,
            State = state.IsSuccess ? state.Data : UnknownState
        });
    }
}
