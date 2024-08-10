namespace Senswave.DataSources.Api.Brokers.Sessions.Features.GetSessions;

public record SessionsDto
{
    public IEnumerable<SessionsListItemDto> Items { get; set; } = [];
}
