using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.DataSource.BrokerAccess;
using Senswave.Integration.Devices.DevicesInHome;

namespace Senswave.Homes.Application.Homes.Features.AssignHomeDataSource;

internal class AssignHomeDataSourceHandler(
    IHomeAccessService accessService,
    IHomeCommandRepository repository,
    IRequestClient<BrokerAccessRequest> requestClient,
    IRequestClient<DevicesInHomeRequest> devicesRequestClient) : ICommandHandler<AssignHomeDataSourceCommand>
{
    public async Task<Result> Handle(AssignHomeDataSourceCommand command, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(command.UserId, command.HomeId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var home = await repository.GetHome(command.HomeId, cancellationToken);

        if (home is null)
            return Result.Failure(AssignHomeDataSourceErrors.HomeNotFound);

        var request = new BrokerAccessRequest
        {
            BrokerId = command.BrokerId,
            UserId = command.UserId
        };

        var response = await requestClient.GetResponse<BrokerAccessResponse>(request);

        if (response.Message.IsFailure)
            return Result.Failure(AssignHomeDataSourceErrors.NotBrokerOwner);

        var isBrokerAssigned = await repository.GetHomesUsingBroker(command.BrokerId, cancellationToken);

        if (isBrokerAssigned > 0)
            return Result.Failure(AssignHomeDataSourceErrors.BrokerAlreadyAssigned);

        var responseDevices = await devicesRequestClient.GetResponse<DevicesInHomeResponse>(new DevicesInHomeRequest
        {
            HomeId = command.HomeId
        });

        if (responseDevices.Message.DevicesCount > 0)
            return Result.Failure(AssignHomeDataSourceErrors.DevicesExist);

        home.DataSourceId = command.BrokerId;

        var result = await repository.UpdateHome(home, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}
