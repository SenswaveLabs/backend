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
            logger.LogWarning("[UserId: {UserId}] [BrokerId: {BrokerId}] Broker not found.", request.UserId, request.BrokerId);
            return Result<IEnumerable<Session>>.Failure(GetSessionsV2Errors.BrokerNotFound);
        }

        var skip = (request.Page - 1) * request.Size;

        var sessions = await sessionRepository.GetBrokerSessions(
            request.UserId,
            request.BrokerId,
            skip,
            request.Size,
            cancellationToken);

        logger.LogInformation("[UserId: {UserId}] [BrokerId: {BrokerId}] [Count: {Count}] [Page: {Page}] [Size: {Size}] Found sessions on page.",
            request.UserId, request.BrokerId, sessions.Count, request.Page, request.Size);
        return Result<IEnumerable<Session>>.Success(sessions);
    }
}
