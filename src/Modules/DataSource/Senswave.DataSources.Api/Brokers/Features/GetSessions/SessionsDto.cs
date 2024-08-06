namespace Senswave.DataSources.Api.Brokers.Features.GetSessions;

public class SessionsDto
{
    public IEnumerable<SessionsListItemDto> Items { get; set; } = [];
}
