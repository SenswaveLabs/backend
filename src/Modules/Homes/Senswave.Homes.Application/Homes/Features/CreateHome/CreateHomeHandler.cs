using Senswave.Homes.Application.Homes.Features.AssignHomeDataSource;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Integration.DataSource.BrokerAccess;

namespace Senswave.Homes.Application.Homes.Features.CreateHome;

public class CreateHomeHandler(
    TimeProvider timeProvider,
    IOptions<HomeModuleOptions> options,
    IHomeQueryRepository queryRepository,
    IHomeCommandRepository repository,
    IRequestClient<BrokerAccessRequest> requestClient,
    IPublishMessageBus messageBus,
    ILogger<CreateHomeHandler> logger) : ICommandHandler<CreateHomeCommand, Home>
{
    public async Task<Result<Home>> Handle(CreateHomeCommand request, CancellationToken cancellationToken)
    {
        var exists = await repository.HomeExists(request.UserId, request.Name, cancellationToken);

        if (exists)
        {
            logger.LogWarning("[UserId: {UserId}] [Name: {Name}] Home with this name already exists.", request.UserId, request.Name);
            return Result<Home>.Failure(CreateHomeErrors.NameAlreadyUsed);
        }

        DataSourceReference? dataSourceReference = null;

        if (request.DataSourceId.HasValue && request.DataSourceId.Value != Guid.Empty)
        {
            var brokerRequest = new BrokerAccessRequest
            {
                BrokerId = request.DataSourceId.Value,
                UserId = request.UserId
            };

            var response = await requestClient.GetResponse<BrokerAccessResponse>(brokerRequest, cancellationToken);

            if (response.Message.IsFailure)
            {
                logger.LogError("[UserId: {UserId}] [DataSourceId: {DataSourceId}] Failed to access data source.", request.UserId, request.DataSourceId.Value);
                return Result<Home>.Failure(AssignHomeDataSourceErrors.DataSourceIsNotOwned);
            }

            var dataSourceUsed = await repository.CountHomeByDataSourceId(request.DataSourceId.Value, cancellationToken);

            if (dataSourceUsed > 0)
            {
                logger.LogWarning("[UserId: {UserId}] [DataSourceId: {DataSourceId}] Data source is already assigned to another home.", request.UserId, request.DataSourceId.Value);
                return Result<Home>.Failure(AssignHomeDataSourceErrors.DataSourceAlreadyUsed);
            }

            dataSourceReference = new DataSourceReference
            {
                DataSourceId = request.DataSourceId.Value
            };
        }

        Location? location = null;

        if (request.Longitude != double.MinValue && request.Latitude != double.MinValue)
        {
            location = new()
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude
            };
        }

        //TODO: Redis Lock per User

        var currentUserHomes = await queryRepository.CountOwnedHomesByUser(request.UserId, cancellationToken);

        if (options.Value.Limits.Homes <= currentUserHomes)
        {
            logger.LogError("[UserId: {UserId}] [Limit: {Limit}] Cannot create home, limit reached.", request.UserId, options.Value.Limits.Homes);
            return Result<Home>.Failure(CreateHomeErrors.LimitOfHomesReached);
        }

        var home = new Home
        {
            OwnerId = request.UserId,
            Name = request.Name,
            Icon = request.Icon,
            DataSourceReference = dataSourceReference,
            Location = location,
        };

        var result = await repository.CreateHome(home, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[UserId: {UserId}] Failed to create home.", request.UserId);
            return Result<Home>.Failure(result.Errors);
        }

        await messageBus.Publish(new HomeChangedEvent
        {
            OccurredAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            HomeId = home.Id,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Created,
            TargetUserIds = [request.UserId]
        }, cancellationToken);

        return Result<Home>.Success(home);
    }
}
