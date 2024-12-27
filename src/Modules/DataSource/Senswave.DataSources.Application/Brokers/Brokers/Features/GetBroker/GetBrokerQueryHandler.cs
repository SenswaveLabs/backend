using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetBroker;

public class GetBrokerQueryHandler(IBrokerQueryRepository repository) : IQueryHandler<GetBrokerQuery, Broker>
{
    public async Task<Result<Broker>> Handle(GetBrokerQuery request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.UserId, request.BrokerId, cancellationToken);

        if (broker is null)
            return Result<Broker>.Failure([GetBrokerErrors.NotFound]);

        return Result<Broker>.Success(broker);
    }
}
