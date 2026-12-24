using Senswave.DataSources.Domain.Brokers.Brokers.Repositories;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

namespace Senswave.DataSources.Application.Brokers.Sessions.GetSessionsV2;

public class GetSessionsV2Handler(
    ISubscribtionQueryRepository brokerRepository,
    ISessionQueryRepository sessionRepository,
    ILogger<GetSessionsV2Handler> logger) : IQueryHandler<GetSessionsV2Query, IEnumerable<Session>>
{
    public async Task<Result<IEnumerable<Session>>> Handle(GetSessionsV2Query request, CancellationToken cancellationToken)
    {
        var ownsBroker = await brokerRepository.BrokerExistsForOwner(request.BrokerId, request.UserId, cancellationToken);

        if (!ownsBroker)
        {
            logger.LogWarning("[User: {userId}] [Broker: {brokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result<IEnumerable<Session>>.Failure(GetSessionsV2Errors.BrokerNotFound);
        }

        var skip = (request.Page - 1) * request.Size;

        var sessions = await sessionRepository.GetBrokerSessions(
            request.UserId,
            request.BrokerId,
            skip,
            request.Size,
            cancellationToken);

        logger.LogInformation("[User: {userId}] [Broker: {brokerId}] Found {count} sessions on page {page} with size {size}.",
            request.UserId, request.BrokerId, sessions.Count, request.Page, request.Size);
        return Result<IEnumerable<Session>>.Success(sessions);
    }
}
