using Senswave.DataSources.Domain.Brokers.Sessions.Entities;
using Senswave.DataSources.Domain.Brokers.Sessions.Repositories;

namespace Senswave.DataSources.Application.Brokers.Sessions.GetSession;

public class GetSessionHandler(
    ISessionRepository repository,
    ILogger<GetSessionHandler> logger) 
    : IQueryHandler<GetSessionQuery, Session>
{
    public async Task<IResult<Session>> Handle(GetSessionQuery request, CancellationToken cancellationToken)
    {
        var session = await repository.GetBrokerSessionWithLogs(
            request.BrokerId, 
            request.SessionId, 
            request.UserId, 
            cancellationToken);

        if (session is null)
            return Result<Session>.Failure([GetSessionErrors.SessionNotFound]);

        logger.LogDebug("[User: {userId}][Session: {sessionId}] Session found for user.", 
            request.UserId, 
            request.SessionId);

        return Result<Session>.Success(session);
    }
}
