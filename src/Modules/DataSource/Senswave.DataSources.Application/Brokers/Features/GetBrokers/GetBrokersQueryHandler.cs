using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Features.GetBrokers;

public class GetBrokersHandler(IBrokerRepository repository) : IQueryHandler<GetBrokersQuery, IEnumerable<Broker>>
{
    public async Task<IResult<IEnumerable<Broker>>> Handle(GetBrokersQuery request, CancellationToken cancellationToken)
    {
        var skip = (request.Page - 1) * request.Size;

        var brokers = await repository.GetBrokers(request.UserId, skip, request.Size, cancellationToken);

        if (brokers.Count == 0)
            return Result<IEnumerable<Broker>>.Failure([GetBrokersErrors.BrokersNotFound]);

        return Result<IEnumerable<Broker>>.Success(brokers);
    }
}
