using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Features.GetClient;

internal sealed class GetClientStateHandler(IConnectionRepository connectionRepository) : IQueryHandler<GetClientStateQuery, GetClientStateModel>
{
    public async Task<IResult<GetClientStateModel>> Handle(GetClientStateQuery request, CancellationToken cancellationToken)
    {
        var connection = await connectionRepository.GetConnection(request.BrokerId, request.UserId, cancellationToken);

        if (connection is null)
            return Result<GetClientStateModel>.Failure([GetClientStateErrors.ConnectionNotFound]);

        var response = new GetClientStateModel
        {
            ConnectionStatus = connection.Status
        };

        return Result<GetClientStateModel>.Success(response);
    }
}
