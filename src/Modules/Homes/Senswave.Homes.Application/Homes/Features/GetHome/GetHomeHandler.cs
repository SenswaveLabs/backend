using Senswave.Homes.Application.Homes.Models;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.DataSource.States;

namespace Senswave.Homes.Application.Homes.Features.GetHome;

public class GetHomeHandler(
    ILogger<GetHomeHandler> logger,
    IRequestClient<DataSourceStatesRequest> client,
    IHomeAccessService accessService,
    IHomeQueryRepository repository) : IQueryHandler<GetHomeQuery, GetHomeModel>
{
    public async Task<Result<GetHomeModel>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.HomeId, cancellationToken);

        if (!canDisplay)
            return Result<GetHomeModel>.Failure(canDisplay.Errors);

        var home = await repository.GetHomeWithRooms(request.HomeId, cancellationToken);

        if (home is null)
        {
            logger.LogWarning("[UserId: {UserId}] [HomeId: {HomeId}] Home not found.", request.UserId, request.HomeId);
            return Result<GetHomeModel>.Failure(GetHomeErrors.HomeNotFound);
        }

        var canManage = await accessService.CanManage(request.UserId, request.HomeId, cancellationToken);

        var model = new GetHomeModel
        {
            Home = home,
            CanManage = canManage.IsSuccess
        };

        if (home.DataSourceReference is not null)
        {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(7500);

            try
            {
                var internalRequest = new DataSourceStatesRequest
                {
                    DataSourceReferenceIds = [home.DataSourceReference!.DataSourceId]
                };

                var response = await client.GetResponse<DataSourceStatesResponse>(internalRequest, cts.Token);
                var dataSource = response.Message.DataSources.FirstOrDefault();

                model.DataSource = new()
                {
                    Id = home.DataSourceReference!.DataSourceId,
                    Name = dataSource?.Name ?? string.Empty,
                    State = dataSource?.State ?? string.Empty
                };
            }
            catch (OperationCanceledException ex)
            {
                logger.LogError(ex, "[HomeId: {HomeId}] Timed out while retrieving data source state.", request.HomeId);

                model.DataSource = new()
                {
                    Id = home.DataSourceReference!.DataSourceId,
                    State = "Empty"
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[HomeId: {HomeId}] Failed to retrieve data source state.", request.HomeId);
                model.DataSource = new()
                {
                    Id = home.DataSourceReference!.DataSourceId,
                    State = "Empty"
                };
            }
        }

        logger.LogInformation("[UserId: {UserId}] [HomeId: {HomeId}] Retrieved home details.", request.UserId, request.HomeId);
        return Result<GetHomeModel>.Success(model);
    }
}
