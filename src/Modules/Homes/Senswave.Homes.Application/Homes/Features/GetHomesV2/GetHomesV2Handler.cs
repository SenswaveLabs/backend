using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Integration.DataSource.States;

namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Handler(
    IHomeQueryRepository repository,
    IHomeSharingQueryRepository sharingRepository,
    IRequestClient<DataSourceStatesRequest> client,
    ILogger<GetHomesV2Handler> logger)
    : IQueryHandler<GetHomesV2Query, IEnumerable<GetHomeModel>>
{
    private static readonly TimeSpan DataSourceStateTimeout = TimeSpan.FromSeconds(7.5);

    private const string UnknownState = "Empty";

    public async Task<Result<IEnumerable<GetHomeModel>>> Handle(GetHomesV2Query request, CancellationToken cancellationToken)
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

        var dataSources = await GetDataSources(allHomesToReturn, cancellationToken);

        var resultModels = allHomesToReturn
            .Select(home => new GetHomeModel
            {
                Home = home,
                CanManage = home.OwnerId == request.UserId
                    || (sharingDict.TryGetValue(home.Id, out var sharingType) && sharingType >= HomeSharingType.Manage),
                DataSource = home.DataSourceReference is null
                    ? null
                    : dataSources.GetValueOrDefault(home.DataSourceReference.DataSourceId)
                        ?? new DataSourceModel { Id = home.DataSourceReference.DataSourceId, State = UnknownState }
            })
            .ToList();

        logger.LogInformation("[UserId: {UserId}] [Count: {Count}] Retrieved homes.", request.UserId, resultModels.Count);
        return Result<IEnumerable<GetHomeModel>>.Success(resultModels);
    }

    private async Task<Dictionary<Guid, DataSourceModel>> GetDataSources(List<Home> homes, CancellationToken cancellationToken)
    {
        var dataSourceIds = homes
            .Where(home => home.DataSourceReference is not null)
            .Select(home => home.DataSourceReference!.DataSourceId)
            .Distinct()
            .ToList();

        if (dataSourceIds.Count == 0)
            return [];

        using var stateTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stateTimeout.CancelAfter(DataSourceStateTimeout);

        try
        {
            var response = await client.GetResponse<DataSourceStatesResponse>(
                new DataSourceStatesRequest { DataSourceReferenceIds = dataSourceIds },
                stateTimeout.Token);

            return response.Message.DataSources.ToDictionary(
                x => x.DataSourceReferenceId,
                x => new DataSourceModel { Id = x.DataSourceReferenceId, Name = x.Name, State = x.State });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Count: {Count}] Failed to retrieve states of data sources.", dataSourceIds.Count);
            return [];
        }
    }
}
