using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.GetHomeDataSourceState;

public class GetHomeDataSourceStateHandler(
    IHomeAccessService accessService,
    IHomeQueryRepository repository,
    IHomeDataSourceService dataSourceService,
    ILogger<GetHomeDataSourceStateHandler> logger) : IQueryHandler<GetHomeDataSourceStateQuery, List<DataSourceModel>>
{
    private const string UnknownState = "Empty";

    public async Task<Result<List<DataSourceModel>>> Handle(GetHomeDataSourceStateQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result<List<DataSourceModel>>.Failure(canDisplay.Errors);

        var home = await repository.GetHome(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Home not found.", request.UserId, request.HomeId);
            return Result<List<DataSourceModel>>.Failure(GetHomeDataSourceStateErrors.HomeNotFound);
        }

        List<Guid> dataSourceIds = home.DataSourceReference is null ? [] : [home.DataSourceReference.DataSourceId];
        var states = await dataSourceService.GetStates(dataSourceIds, cancellationToken);

        return Result<List<DataSourceModel>>.Success(
        [
            .. dataSourceIds.Select(id => new DataSourceModel
            {
                Id = id,
                State = states.IsSuccess ? states.Data.GetValueOrDefault(id, UnknownState) : UnknownState
            })
        ]);
    }
}
