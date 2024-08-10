using Senswave.DataSources.Api.Brokers.Sessions.Features.GetSession;
using Senswave.DataSources.Api.Brokers.Sessions.Features.GetSessions;
using Senswave.DataSources.Domain.Brokers.Sessions.Entities;

namespace Senswave.DataSources.Api.Brokers.Sessions.Extensions;

public static class SessionExtensions
{
    public static SessionsListItemDto ToListItemDto(this Session session) => new()
    {
        Id = session.Id,
        CreatedAtUtc = session.CreatedAtUtc,
        UpdatedAtUtc = session.UpdatedAtUtc,
        Finished = session.Finished,
    };

    public static SessionDto ToDto(this Session session) => new()
    {
        Id = session.Id,

        CreatedAtUtc = session.CreatedAtUtc,
        UpdatedAtUtc = session.UpdatedAtUtc,

        Logs = session.Logs.Select(x => x.ToDto())
    };

    public static LogDto ToDto(this Log log) => new()
    {
        Id = log.Id,
        EventType = log.Type.ToString(),
        Data = log.Data,
        CreatedAtUtc = log.CreatedAtUtc
    };
}
