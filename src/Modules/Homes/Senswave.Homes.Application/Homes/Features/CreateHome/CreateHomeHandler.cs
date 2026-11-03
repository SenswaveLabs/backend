using MassTransit;
using Senswave.Homes.Application.Homes.Features.AssignHomeDataSource;
using Senswave.Homes.Domain;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Integration.DataSource.BrokerAccess;

namespace Senswave.Homes.Application.Homes.Features.CreateHome;

public class CreateHomeHandler(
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
            logger.LogWarning("[User: {UserId}] Home with name '{Name}' already exists.", request.UserId, request.Name);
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
                logger.LogError("[User: {UserId}] Failed to access data source {DataSourceId}.", request.UserId, request.DataSourceId.Value);
                return Result<Home>.Failure(AssignHomeDataSourceErrors.DataSourceIsNotOwned);
            }

            var dataSourceUsed = await repository.CountHomeByDataSourceId(request.DataSourceId.Value, cancellationToken);

            if (dataSourceUsed > 0)
            {
                logger.LogWarning("[User: {UserId}] Data source {DataSourceId} is already assigned to another home.", request.UserId, request.DataSourceId.Value);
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
            logger.LogError("[User: {UserId}] Cannot create home, limit reached: {Limit}.", request.UserId, options.Value.Limits.Homes);
            return Result<Home>.Failure(CreateHomeErrors.LimitOfHomesReached);
        }

        var home = new Home
        {
            OwnerId = request.UserId,
            Name = request.Name,
            Icon = request.Icon,
            DataSourceReference = dataSourceReference,
            Location = location,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = await repository.CreateHome(home, cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("[User: {UserId}] Failed to create home.", request.UserId);
            return Result<Home>.Failure(result.Errors);
        }

        await messageBus.Publish(new HomeChangedEvent
        {
            HomeId = home.Id,
            Resource = HomeChangeResource.Topology,
            Change = HomeChangeKind.Created,
            TargetUserIds = [request.UserId]
        }, cancellationToken);

        return Result<Home>.Success(home);
    }
}
