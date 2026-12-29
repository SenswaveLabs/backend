
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtions;
using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtionsV2;

public class GetSubscribtionsV2QueryHandler(
    ISubscribtionQueryRepository repository,
    ILogger<GetSubscribtionsV2QueryHandler> logger) : IQueryHandler<GetSubscribtionsV2Query, IEnumerable<Subscribtion>>
{
    public async Task<Result<IEnumerable<Subscribtion>>> Handle(GetSubscribtionsV2Query request, CancellationToken cancellationToken)
    {
        var brokerExists = await repository.BrokerExists(request.BrokerId, cancellationToken);

        if (!brokerExists)
        {
            logger.LogWarning("[BrokerId: {BrokerId}] Broker not found.", request.BrokerId);
            return Result<IEnumerable<Subscribtion>>.Failure(GetSubscribtionsErrors.BrokerNotFound);
        }

        var skip = (request.Page - 1) * request.Size;

        var subscribtions = await repository.GetSubscribtions(request.UserId, request.BrokerId, skip, request.Size, cancellationToken);

        if (subscribtions.Count == 0)
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [Page: {Page}] [Size: {Size}] No subscriptions found on page, returning empty list.", request.BrokerId, request.Page, request.Size);
        }
        else
        {
            logger.LogInformation("[BrokerId: {BrokerId}] [Count: {Count}] [Page: {Page}] [Size: {Size}] Found subscriptions on page.", request.BrokerId, subscribtions.Count, request.Page, request.Size);
        }

        return Result<IEnumerable<Subscribtion>>.Success(subscribtions);
    }
}
