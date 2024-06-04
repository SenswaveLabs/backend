using Senswave.DataSources.Domain.Connection.Repositories;
using Senswave.DataSources.Domain.Connection.Services;

namespace Senswave.DataSources.Application.Connection.Features.StopConnection;

internal class StopConnectionHandler(
    IConnectionClientService brokerConnectionService, 
    IConnectionRepository connectionRepository)
    : ICommandHandler<StopConnectionCommand>
{
    public async Task<IResult> Handle(StopConnectionCommand request, CancellationToken cancellationToken)
    {
        var connectionAccess = await connectionRepository.UserHasAccessToConnection(request.BrokerId, request.UserId, cancellationToken);

        if (!connectionAccess)
            return Result.Failure([StopConnectionErrors.ConnectionNotFound]);

        var exists = brokerConnectionService.ConnectionExists(request.BrokerId);

        if (!exists)
            return Result.Success();

        await brokerConnectionService.StopAndRemoveConnection(request.BrokerId);

        return Result.Success();
    }
}
