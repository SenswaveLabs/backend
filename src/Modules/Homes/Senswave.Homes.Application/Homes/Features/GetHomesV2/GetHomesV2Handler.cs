using Senswave.Abstractions.Access;
using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Homes.Domain.Sharings.Extensions;
using Senswave.Homes.Domain.Sharings.Repositories;

namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Handler(
    IHomeQueryRepository repository,
    IHomeSharingQueryRepository sharingRepository,
    IHomeDataSourceService dataSourceService,
    ILogger<GetHomesV2Handler> logger)
    : IQueryHandler<GetHomesV2Query, IEnumerable<HomeV2Model>>
{
    public async Task<Result<IEnumerable<HomeV2Model>>> Handle(GetHomesV2Query request, CancellationToken cancellationToken)
    {
        var page = (request.Page - 1) * request.Size;

        var homes = await repository
            .GetHomes(request.UserId, page, request.Size, cancellationToken);

        var homeSharings = await sharingRepository
            .GetAllHomeSharingToUser(request.UserId, HomeSharingType.Display, cancellationToken);

        var sharedHomes = homeSharings
            .Select(x => x.Home)
            .ToList();

        var allHomesToReturn = homes
            .Concat(sharedHomes)
            .DistinctBy(x => x.Id)
            .ToList();

        var sharingDict = homeSharings
            .GroupBy(x => x.HomeId)
            .ToDictionary(g => g.Key, g => g.First().SharingType);

        var dataSourceIds = allHomesToReturn
            .Where(x => x.DataSourceReference is not null)
            .Select(x => x.DataSourceReference!.DataSourceId)
            .Distinct()
            .ToList();

        var names = await dataSourceService.GetNames(dataSourceIds, cancellationToken);

        var resultModels = allHomesToReturn
            .Select(home => new HomeV2Model
            {
                Home = home,
                Access = home.OwnerId == request.UserId
                    ? AccessLevel.Owner
                    : sharingDict.GetValueOrDefault(home.Id, HomeSharingType.Empty).ToAccessLevel(),
                DataSources = home.DataSourceReference is null
                    ? []
                    :
                    [
                        new DataSourceModel
                        {
                            Id = home.DataSourceReference.DataSourceId,
                            Name = names.GetValueOrDefault(home.DataSourceReference.DataSourceId, string.Empty)
                        }
                    ]
            })
            .ToList();

        logger.LogInformation("[User: {UserId}] Retrieved {Count} homes.", request.UserId, resultModels.Count);
        return Result<IEnumerable<HomeV2Model>>.Success(resultModels);
    }
}
