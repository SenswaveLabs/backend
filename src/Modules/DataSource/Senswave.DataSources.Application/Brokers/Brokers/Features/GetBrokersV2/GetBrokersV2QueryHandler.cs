using Microsoft.Extensions.Logging;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokersV2;

public class GetBrokersV2QueryHandler(
    IBrokerQueryRepository repository,
    ILogger<GetBrokersV2QueryHandler> logger) : IQueryHandler<GetBrokersV2Query, IEnumerable<Broker>>
{
    public async Task<Result<IEnumerable<Broker>>> Handle(GetBrokersV2Query request, CancellationToken cancellationToken)
    {
        var skip = (request.Page - 1) * request.Size;

        var brokers = await repository.GetBrokers(request.UserId, skip, request.Size, cancellationToken);

        logger.LogInformation("[User: {userId}] Found {count} brokers for page {page} with size {size}.", request.UserId, brokers.Count, request.Page, request.Size);
        return Result<IEnumerable<Broker>>.Success(brokers);
    }
}
