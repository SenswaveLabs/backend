using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Features.GetBroker;

public class GetBrokerQueryHandler(IBrokerRepository repository) : IQueryHandler<GetBrokerQuery, Broker>
{
    public async Task<IResult<Broker>> Handle(GetBrokerQuery request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.BrokerId, request.UserId, cancellationToken);

        if (broker == null)
            return Result<Broker>.Failure([GetBrokerErrors.NotFound]);

        return Result<Broker>.Success(broker);
    }
}
