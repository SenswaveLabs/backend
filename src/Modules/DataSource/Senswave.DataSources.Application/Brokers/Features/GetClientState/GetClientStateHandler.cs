using MassTransit;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;

namespace Senswave.DataSources.Application.Brokers.Features.GetClient;

internal sealed class GetClientStateHandler(IConnectionRepository connectionRepository, IRequestClient<ClientStateRequest> requestClient) : IQueryHandler<GetClientStateQuery, GetClientStateModel>
{
    public async Task<IResult<GetClientStateModel>> Handle(GetClientStateQuery request, CancellationToken cancellationToken)
    {
        var connection = await connectionRepository.GetConnection(request.BrokerId, request.UserId, cancellationToken);

        if (connection is null)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.ConnectionNotFound]);

        var state = await requestClient.GetResponse<ClientStateResponse>(new ClientStateRequest { BrokerId = request.BrokerId}, cancellationToken);

        if (state.Message.IsFailure)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.FailedToGetStatus]);

        var response = new GetClientStateModel
        {
            State = (ClientState) state.Message.ClientState,
        };

        return Result<GetClientStateModel>.Success(response);
    }
}
