using Senswave.DataSources.Api.Brokers.Features.GetSessions;
using Senswave.DataSources.Domain.Brokers.Entities;

namespace Senswave.DataSources.Api.Brokers.Extensions;

public static class SessionExtensions
{
    public static SessionsListItemDto ToListItemDto(this Session session) => new()
    {
        Id = session.Id,
        CreatedAtUtc = session.CreatedAtUtc,
        UpdatedAtUtc = session.UpdatedAtUtc,
        Finished = session.Finished,
    };
}
