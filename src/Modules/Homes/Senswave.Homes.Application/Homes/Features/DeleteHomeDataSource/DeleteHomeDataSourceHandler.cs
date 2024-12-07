using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Homes.Domain.Homes.Services;
using Senswave.Integration.Devices.DevicesInHome;

namespace Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;

internal class DeleteHomeDataSourceHandler(
    IHomeAccessService accessService,
    IHomeCommandRepository repository,
    IRequestClient<DevicesInHomeRequest> devicesRequestClient) : ICommandHandler<DeleteHomeDataSourceCommand>
{
    public async Task<Result> Handle(DeleteHomeDataSourceCommand command, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.IsOwner(command.UserId, command.HomeId, cancellationToken);

        if (!isOwner)
            return Result.Failure(isOwner.Errors);

        var home = await repository.GetHome(command.HomeId, cancellationToken);

        if (home is null)
            return Result.Failure([DeleteHomeDataSourceErrors.HomeNotFound]);

        if (home.DataSourceId is null || home.DataSourceId == Guid.Empty)
            return Result.Success();

        var devicesInHomeRequest = new DevicesInHomeRequest
        {
            HomeId = command.HomeId
        };

        var responseDevices = await devicesRequestClient.GetResponse<DevicesInHomeResponse>(devicesInHomeRequest, cancellationToken);

        if (responseDevices.Message.DevicesCount > 0)
            return Result.Failure([DeleteHomeDataSourceErrors.DevicesExist]);

        home.DataSourceId = null;

        var result = await repository.UpdateHome(home, cancellationToken);

        if (result.IsFailure)
            return Result.Failure(result.Errors);

        return Result.Success();
    }
}
