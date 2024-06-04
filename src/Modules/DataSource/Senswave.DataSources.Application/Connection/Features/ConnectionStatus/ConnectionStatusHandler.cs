
using MassTransit;
using Senswave.DataSources.Domain.Connection.Enums;
using Senswave.DataSources.Domain.Connection.Repositories;
using Senswave.DataSources.Domain.Connection.Services;

namespace Senswave.DataSources.Application.Connection.Features.ConnectionStatus;

internal sealed class ConnectionStatusHandler(IConnectionRepository connectionRepository, IConnectionClientService connectionClientService) : IQueryHandler<ConnectionStatusQuery, ConnectionStatusModel>
{
    public async Task<IResult<ConnectionStatusModel>> Handle(ConnectionStatusQuery request, CancellationToken cancellationToken)
    {
        var access = await connectionRepository.UserHasAccessToConnection(request.BrokerId, request.UserId, cancellationToken);

        if (!access)
            return Result<ConnectionStatusModel>.Failure([ConnectionStatusErrors.ConnectionNotFound]);

        var exists = connectionClientService.ConnectionExists(request.BrokerId);
        
        if (!exists)
        {
            var status = new ConnectionStatusModel 
            { 
                ConnectionStatus = ClientConnectionStatus.Disconnected 
            };

            return Result<ConnectionStatusModel>.Success(status);
        }

        var connectionResult = connectionClientService.GetConnection(request.BrokerId);

        if (connectionResult.IsFailure)
            return Result<ConnectionStatusModel>.Failure([ConnectionStatusErrors.ConnectionNotFound]);

        var connection = connectionResult.Data;

        if (connection.IsWorking)
        {
            var successResponse = new ConnectionStatusModel
            {
                ConnectionStatus = ClientConnectionStatus.Connected
            };

            return Result<ConnectionStatusModel>.Success(successResponse);
        }

        //TODO: Connection Error with logs -> todo when logs model for connection
        var response = new ConnectionStatusModel
        {
            ConnectionStatus = ClientConnectionStatus.ConnectionError
        };

        return Result<ConnectionStatusModel>.Success(response);
    }
}
