using MassTransit;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.Devices.DevicesInHome;

namespace Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;

internal class DeleteHomeDataSourceHandler(
    IHomeRepository repository,
    IRequestClient<DevicesInHomeRequest> devicesRequestClient)
    : ICommandHandler<DeleteHomeDataSourceCommand>
{
    public async Task<Result> Handle(DeleteHomeDataSourceCommand command, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(command.UserId, command.HomeId, cancellationToken);

        if (home is null)
            return Result.Failure([DeleteHomeDataSourceErrors.HomeNotFound]);

        if (home.DataSourceId is null || home.DataSourceId == Guid.Empty)
            return Result.Success();

        var responseDevices = await devicesRequestClient.GetResponse<DevicesInHomeResponse>(new DevicesInHomeRequest
        {
            HomeId = command.HomeId
        });

        if (responseDevices.Message.DevicesCount > 0)
            return Result.Failure([DeleteHomeDataSourceErrors.DevicesExist]);

        home.DataSourceId = null;

        await repository.UpdateAndSaveHome(home, cancellationToken);

        return Result.Success();
    }
}
