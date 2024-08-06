using Senswave.DataSources.Domain.Brokers.Entities;
using Senswave.DataSources.Domain.Brokers.Repositories;

namespace Senswave.DataSources.Application.Brokers.Features.GetSessions;

public class GetSessionsHandler(ISessionRepository sessionRepository) : IQueryHandler<GetSessionsQuery, IEnumerable<Session>>
{
    public async Task<IResult<IEnumerable<Session>>> Handle(GetSessionsQuery request, CancellationToken cancellationToken)
    {
        var skip = (request.Page - 1) * request.Size;

        var sessions = await sessionRepository.GetBrokerSessions(request.UserId, 
            request.BrokerId,
            skip, 
            request.Size, 
            cancellationToken);

        if (sessions.Count() == 0)
            return Result<IEnumerable<Session>>.Failure([GetSessionsErrors.SessionsNotFound]);

        return Result<IEnumerable<Session>>.Success(sessions);    
    }
}
