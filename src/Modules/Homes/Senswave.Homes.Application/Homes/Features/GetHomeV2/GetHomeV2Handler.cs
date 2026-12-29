using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.GetHomeV2;

public class GetHomeV2Handler(
    IHomeAccessService accessService,
    IHomeQueryRepository repository,
    IHomeDataSourceService dataSourceService,
    ILogger<GetHomeV2Handler> logger) : IQueryHandler<GetHomeV2Query, GetHomeModel>
{
    public async Task<Result<GetHomeModel>> Handle(GetHomeV2Query request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result<GetHomeModel>.Failure(canDisplay.Errors);

        var home = await repository.GetHomeWithRooms(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Home not found.", request.UserId, request.HomeId);
            return Result<GetHomeModel>.Failure(GetHomeV2Errors.HomeNotFound);
        }

        var canManage = await accessService.CanManage(request.UserId, request.HomeId, cancellationToken);

        var model = new GetHomeModel
        {
            Home = home,
            CanManage = canManage.IsSuccess
        };

        if (home.DataSourceReference is not null)
        {
            var dataSourceId = home.DataSourceReference.DataSourceId;
            var names = await dataSourceService.GetNames([dataSourceId], cancellationToken);

            model.DataSource = new DataSourceModel
            {
                Id = dataSourceId,
                Name = names.IsSuccess ? names.Data.GetValueOrDefault(dataSourceId, string.Empty) : string.Empty
            };
        }

        logger.LogInformation("[User: {userId}] [Home: {homeId}] Retrieved home.", request.UserId, request.HomeId);
        return Result<GetHomeModel>.Success(model);
    }
}
