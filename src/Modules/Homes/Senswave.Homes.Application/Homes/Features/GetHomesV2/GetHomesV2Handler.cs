using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Sharings.Enums;
using Senswave.Homes.Domain.Sharings.Repositories;
using Senswave.Integration.DataSource.State;

namespace Senswave.Homes.Application.Homes.Features.GetHomesV2;

public class GetHomesV2Handler(
    IHomeQueryRepository repository,
    IHomeSharingQueryRepository sharingRepository,
    IRequestClient<DataSourceStateRequest> client,
    ILogger<GetHomesV2Handler> logger)
    : IQueryHandler<GetHomesV2Query, IEnumerable<GetHomeModel>>
{
    private static readonly TimeSpan DataSourceStateTimeout = TimeSpan.FromSeconds(7.5);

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

        using var stateTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        stateTimeout.CancelAfter(DataSourceStateTimeout);

        var resultModels = await Task.WhenAll(allHomesToReturn.Select(async home =>
        {
            var isOwner = home.OwnerId == request.UserId;
            var canManage = isOwner || (sharingDict.TryGetValue(home.Id, out var sharingType) && sharingType >= HomeSharingType.Manage);

            return new GetHomeModel
            {
                Home = home,
                CanManage = canManage,
                DataSource = home.DataSourceReference is null
                    ? null
                    : await GetDataSource(home.Id, home.DataSourceReference.DataSourceId, stateTimeout.Token)
            };
        }));

        logger.LogInformation("[User: {UserId}] Retrieved {Count} homes.", request.UserId, resultModels.Length);
        return Result<IEnumerable<GetHomeModel>>.Success(resultModels);
    }

    private async Task<DataSourceModel> GetDataSource(Guid homeId, Guid dataSourceId, CancellationToken cancellationToken)
    {
        try
        {
            var state = await client.GetResponse<DataSourceStateResponse>(
                new DataSourceStateRequest { DataSourceReferenceId = dataSourceId },
                cancellationToken);

            return new DataSourceModel
            {
                Id = dataSourceId,
                Name = state.Message.Name,
                State = state.Message.State
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Home: {HomeId}] Failed to retrieve data source state.", homeId);
            return new DataSourceModel
            {
                Id = dataSourceId,
                State = "Empty"
            };
        }
    }
}
