using MassTransit;
using Senswave.Abstractions.Messaging;
using Senswave.Homes.Domain.Homes.Repositories;
using Senswave.Integration.DataSource.BrokerAccess;
using Senswave.Integration.Devices.DevicesInHome;
using Senswave.Integration.Homes.Events;

namespace Senswave.Homes.Application.Homes.Features.PutHomeBroker;

internal class PutHomeBrokerHandler(IHomeRepository repository, 
    IRequestClient<BrokerAccessRequest> requestClient,
    IRequestClient<DevicesInHomeRequest> devicesRequestClient,
    IMessageBus bus) : ICommandHandler<PutHomeBrokerCommand>
{
    public async Task<IResult> Handle(PutHomeBrokerCommand command, CancellationToken cancellationToken)
    {
        var home = await repository.GetHome(command.UserId, command.HomeId, cancellationToken);

        if (home is null)
            return Result.Failure([PutHomeBrokerErrors.HomeNotFound]);

        var request = new BrokerAccessRequest
        {
            BrokerId = command.BrokerId,
            UserId = command.UserId
        };
        var response = await requestClient.GetResponse<BrokerAccessResponse>(request);

        if (!response.Message.IsGranted)
            return Result.Failure([PutHomeBrokerErrors.NotBrokerOwner]);

        var isBrokerAssigned = await repository.GetHomesUsingBroker(command.BrokerId, cancellationToken);

        if (isBrokerAssigned > 0)
            return Result.Failure([PutHomeBrokerErrors.BrokerAlreadyAssigned]);

        var responseDevices = await devicesRequestClient.GetResponse<DevicesInHomeResponse>(new DevicesInHomeRequest
        {
            HomeId = command.HomeId
        });

        if (responseDevices.Message.DevicesCount > 0)
            return Result.Failure([PutHomeBrokerErrors.DevicesExist]);

        home.DefaultBrokerId = command.BrokerId;

        await repository.UpdateAndSaveHome(home, cancellationToken);

        await bus.Publish(new HomeBrokerAssignedEvent
        {
            HomeId = command.HomeId,
            BrokerId = command.BrokerId
        }, cancellationToken);

        return Result.Success();
    }
}
