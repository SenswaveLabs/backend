namespace Senswave.DataSources.Api.Brokers.Sessions.Features.GetSessions;

public record GetSessionsResponse
{
    public IEnumerable<SessionDto> Items { get; set; } = [];
}
