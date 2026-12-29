using Senswave.Abstractions.Access;
using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;

namespace Senswave.Homes.Application.Homes.Features.GetHomeV2;

public class GetHomeV2Handler(
    IHomeAccessService accessService,
    IHomeQueryRepository repository,
    IHomeDataSourceService dataSourceService,
    ILogger<GetHomeV2Handler> logger) : IQueryHandler<GetHomeV2Query, HomeV2Model>
{
    public async Task<Result<HomeV2Model>> Handle(GetHomeV2Query request, CancellationToken cancellationToken)
    {
        var access = await accessService.GetAccessLevel(request.UserId, request.HomeId, cancellationToken);

        if (!access.CanDisplay())
            return Result<HomeV2Model>.Failure(GetHomeV2Errors.HomeNotFound);

        var home = await repository.GetHomeWithRooms(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogWarning("[User: {userId}] [Home: {homeId}] Home not found.", request.UserId, request.HomeId);
            return Result<HomeV2Model>.Failure(GetHomeV2Errors.HomeNotFound);
        }

        var model = new HomeV2Model
        {
            Home = home,
            Access = access
        };

        if (home.DataSourceReference is not null)
        {
            var dataSourceId = home.DataSourceReference.DataSourceId;
            var names = await dataSourceService.GetNames([dataSourceId], cancellationToken);

            model.DataSources.Add(new DataSourceModel
            {
                Id = dataSourceId,
                Name = names.GetValueOrDefault(dataSourceId, string.Empty)
            });
        }

        logger.LogInformation("[User: {userId}] [Home: {homeId}] Retrieved home.", request.UserId, request.HomeId);
        return Result<HomeV2Model>.Success(model);
    }
}
