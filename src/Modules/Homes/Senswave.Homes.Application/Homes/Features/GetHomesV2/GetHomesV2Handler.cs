using MassTransit;
using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Entities;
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

        var resultModels = new List<GetHomeModel>();

        foreach (var home in allHomesToReturn)
        {
            var isOwner = home.OwnerId == request.UserId;
            var canManage = isOwner || (sharingDict.TryGetValue(home.Id, out var sharingType) && sharingType >= HomeSharingType.Manage);

            var model = new GetHomeModel
            {
                Home = home,
                CanManage = canManage
            };

            if (home.DataSourceReference is not null)
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(7500);

                try
                {
                    var internalRequest = new DataSourceStateRequest
                    {
                        DataSourceReferenceId = home.DataSourceReference.DataSourceId
                    };

                    var homeStateResult = await client.GetResponse<DataSourceStateResponse>(internalRequest, cts.Token);

                    model.DataSource = new DataSourceModel
                    {
                        Id = home.DataSourceReference.DataSourceId,
                        Name = homeStateResult.Message.Name,
                        State = homeStateResult.Message.State
                    };
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[Home: {HomeId}] Failed to retrieve data source state.", home.Id);

                    model.DataSource = new DataSourceModel
                    {
                        Id = home.DataSourceReference.DataSourceId,
                        State = "Empty"
                    };
                }
            }

            resultModels.Add(model);
        }

        logger.LogInformation("[User: {UserId}] Retrieved {Count} homes.", request.UserId, resultModels.Count);
        return Result<IEnumerable<GetHomeModel>>.Success(resultModels);
    }
}
