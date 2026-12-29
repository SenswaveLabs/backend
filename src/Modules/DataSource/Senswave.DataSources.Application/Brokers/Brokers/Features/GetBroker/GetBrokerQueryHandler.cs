using Senswave.DataSources.Domain.Brokers.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetBroker;

public class GetBrokerQueryHandler(
    IBrokerQueryRepository repository,
    ILogger<GetBrokerQueryHandler> logger) : IQueryHandler<GetBrokerQuery, Broker>
{
    public async Task<Result<Broker>> Handle(GetBrokerQuery request, CancellationToken cancellationToken)
    {
        var broker = await repository.GetBroker(request.UserId, request.BrokerId, cancellationToken);

        if (broker is null)
        {
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result<Broker>.Failure(GetBrokerErrors.NotFound);
        }

        logger.LogDebug("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker found.", request.UserId, request.BrokerId);
        return Result<Broker>.Success(broker);
    }
}
