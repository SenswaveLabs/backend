using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtions;

public class GetSubscribtionsQueryHandler(
    ISubscribtionQueryRepository repository,
    ILogger<GetSubscribtionsQueryHandler> logger) : IQueryHandler<GetSubscribtionsQuery, IEnumerable<Subscribtion>>
{
    public async Task<Result<IEnumerable<Subscribtion>>> Handle(GetSubscribtionsQuery request, CancellationToken cancellationToken)
    {
        var brokerExists = await repository.BrokerExists(request.BrokerId, cancellationToken);

        if (!brokerExists)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result<IEnumerable<Subscribtion>>.Failure(GetSubscribtionsErrors.BrokerNotFound);
        }

        var skip = (request.Page - 1) * request.Size;

        var subscribtions = await repository.GetSubscribtions(request.UserId, request.BrokerId, skip, request.Size, cancellationToken);

        if (subscribtions.Count == 0)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] [Page: {Page}] [Size: {Size}] No subscriptions found on page.",
                request.UserId, request.BrokerId, request.Page, request.Size);
            return Result<IEnumerable<Subscribtion>>.Failure(GetSubscribtionsErrors.SubscribtionsNotFound);
        }

        logger.LogInformation("[UserId: {UserId}] [BrokerId: {BrokerId}] [Count: {Count}] [Page: {Page}] [Size: {Size}] Found subscriptions on page.",
            request.UserId, request.BrokerId, subscribtions.Count, request.Page, request.Size);
        return Result<IEnumerable<Subscribtion>>.Success(subscribtions);
    }
}
