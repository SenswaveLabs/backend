using MassTransit;
using Senswave.DataSources.Domain.Brokers.Enums;
using Senswave.DataSources.Domain.Brokers.Repositories;
using Senswave.Integration.DataSource.BrokerConnection.ClientExists;

namespace Senswave.DataSources.Application.Brokers.Features.GetClientState;

internal sealed class GetClientStateHandler(IBrokerRepository brokerRepository, IRequestClient<ClientStateRequest> requestClient) : IQueryHandler<GetClientStateQuery, GetClientStateModel>
{
    public async Task<IResult<GetClientStateModel>> Handle(GetClientStateQuery request, CancellationToken cancellationToken)
    {
        //TODO: Change it to Include Current session if exists?
        var broker = await brokerRepository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker is null)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.BrokerNotFound]);

        var state = await requestClient.GetResponse<ClientStateResponse>(new ClientStateRequest { BrokerId = request.BrokerId }, cancellationToken);

        if (state.Message.IsFailure)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.FailedToGetStatus]);

        var response = new GetClientStateModel
        {
            State = (ClientState)state.Message.ClientState,
        };

        return Result<GetClientStateModel>.Success(response);
    }
}
