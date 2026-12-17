using Senswave.Homes.Application.Homes.Features.AssignHomeDataSource;
using Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;
using Senswave.Homes.Domain.Homes;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Integration.DataSource.BrokerAccess;
using Senswave.Integration.DataSource.DeleteAllSubscribtions;
using Senswave.Integration.Devices.DevicesInHome;

namespace Senswave.Homes.Application.Homes.Features.UpdateHome;

public class UpdateHomeHandler(
    IHomeAccessService accessService,
    IHomeCommandRepository repository,
    IRequestClient<BrokerAccessRequest> brokerAccessClient,
    IRequestClient<DevicesInHomeRequest> devicesClient,
    IRequestClient<DeleteAllSubscribtionsRequest> subscriptionsClient,
    IPublishMessageBus messageBus,
    ILogger<UpdateHomeHandler> logger) : ICommandHandler<UpdateHomeCommand, Home>
{
    public async Task<Result<Home>> Handle(UpdateHomeCommand request, CancellationToken cancellationToken)
    {
        var canManage = await accessService.CanManage(request.UserId, request.HomeId, cancellationToken);

        if (!canManage)
            return Result<Home>.Failure(canManage.Errors);

        var home = await repository.GetHome(request.HomeId, cancellationToken);

        if (home == null)
        {
            logger.LogError("[User: {UserId}] [Home: {HomeId}] Home not found.", request.UserId, request.HomeId);
            return Result<Home>.Failure(UpdateHomeError.HomeNotFound);
        }

        if (!string.IsNullOrEmpty(request.Icon) && request.Icon != home.Icon && !HomeIconCatalog.Keys.Contains(request.Icon))
            return Result<Home>.Failure(UpdateHomeError.UnsupportedIcon);

        var nameChanged = !string.IsNullOrEmpty(request.Name) && request.Name != home.Name;
        if (nameChanged)
        {
            var homeWithNameExists = await repository.HomeExists(request.UserId, request.Name, cancellationToken);

            if (homeWithNameExists)
            {
                logger.LogWarning("[User: {UserId}] [Home: {HomeId}] Home with name '{Name}' already exists.",
                    request.UserId,
                    request.HomeId,
                    request.Name);

                return Result<Home>.Failure(UpdateHomeError.HomeNameUsed);
            }
        }

        var previousDataSourceId = home.DataSourceReference?.DataSourceId;
        var dataSourceChanged = request.DataSourceIdSpecified && previousDataSourceId != request.DataSourceId;

        if (dataSourceChanged)
        {
            var isOwner = await accessService.IsOwner(request.UserId, request.HomeId, cancellationToken);

            if (!isOwner)
                return Result<Home>.Failure(isOwner.Errors);

            // Devices block only a change of an existing data source. A home whose broker was
            // deleted must be able to get a new one.
            if (previousDataSourceId is not null)
            {
                var devices = await devicesClient.GetResponse<DevicesInHomeResponse>(new DevicesInHomeRequest
                {
                    HomeId = request.HomeId
                }, cancellationToken);

                if (devices.Message.DevicesCount > 0)
                    return Result<Home>.Failure(AssignHomeDataSourceErrors.DevicesExist);
            }

            if (request.DataSourceId is Guid dataSourceId)
            {
                var brokerAccess = await brokerAccessClient.GetResponse<BrokerAccessResponse>(new BrokerAccessRequest
                {
                    BrokerId = dataSourceId,
                    UserId = request.UserId
                }, cancellationToken);

                if (brokerAccess.Message.IsFailure)
                    return Result<Home>.Failure(AssignHomeDataSourceErrors.DataSourceIsNotOwned);

                if (await repository.CountHomeByDataSourceId(dataSourceId, cancellationToken) > 0)
                    return Result<Home>.Failure(AssignHomeDataSourceErrors.DataSourceAlreadyUsed);
            }

            if (previousDataSourceId is Guid oldDataSourceId)
            {
                var cleanup = await subscriptionsClient.GetResponse<DeleteAllSubscribtionsResponse>(new DeleteAllSubscribtionsRequest
                {
                    DataSourceId = oldDataSourceId
                }, cancellationToken);

                if (cleanup.Message.IsFailure)
                    return Result<Home>.Failure(DeleteHomeDataSourceErrors.FailedToCleanSubscribtionsForDataSource);
            }

            home.DataSourceReference = request.DataSourceId is Guid newDataSourceId
                ? new DataSourceReference
                {
                    HomeId = home.Id,
                    Home = home,
                    DataSourceId = newDataSourceId
                }
                : null;
        }

        if (nameChanged)
            home.Name = request.Name;

        if (!string.IsNullOrEmpty(request.Icon))
            home.Icon = request.Icon;

        UpdateLocation(home, request);

        var result = await repository.UpdateHome(home, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[User: {UserId}] [Home: {HomeId}] Failed to update home.",
                request.UserId,
                request.HomeId);

            return Result<Home>.Failure(result.Errors);
        }

        logger.LogInformation("[User: {UserId}] [Home: {HomeId}] Home updated successfully.",
            request.UserId,
            request.HomeId);

        await messageBus.Publish(new HomeChangedEvent
        {
            HomeId = request.HomeId,
            Resource = HomeChangeResource.Metadata,
            Change = HomeChangeKind.Updated
        }, cancellationToken);

        if (dataSourceChanged)
        {
            await messageBus.Publish(new HomeDataSourceTopologyChangedEvent
            {
                HomeId = request.HomeId,
                PreviousDataSourceId = previousDataSourceId,
                CurrentDataSourceId = request.DataSourceId,
                Change = request.DataSourceId is null
                    ? HomeChangeKind.Deleted
                    : previousDataSourceId is null ? HomeChangeKind.Created : HomeChangeKind.Updated
            }, cancellationToken);
        }

        return Result<Home>.Success(home);
    }

    private void UpdateLocation(Home home, UpdateHomeCommand request)
    {
        if (request.RemoveLocalization)
        {
            home.Location = null;

            logger.LogInformation("[Home: {homeId}] Removed location for home.", home.Id);
            return;
        }

        if (home.Location == null && request.Longitude != double.MinValue && request.Latitude != double.MinValue)
        {

            home.Location = new Location()
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                Home = home
            };

            logger.LogInformation("[Home: {homeId}] Created location for home.",
                home.Id);

            return;
        }

        if (home.Location == null)
            return;

        if (request.Longitude != double.MinValue && request.Longitude != home.Location.Longitude)
        {
            logger.LogInformation("[Home: {homeId}] Updated longitude for home.",
                home.Id);

            home.Location.Longitude = request.Longitude;
        }

        if (request.Latitude != double.MinValue && request.Latitude != home.Location.Latitude)
        {
            logger.LogInformation("[Home: {homeId}] Updated latitude for home.",
                home.Id);

            home.Location.Latitude = request.Latitude;
        }
    }
}
